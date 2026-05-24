import {Answer, Question, ChatResponse} from "../../Interfaces";
import {handelOptIn, postAnswers} from "../Exports/ExportChatAndScroll";

const container = document.getElementById("Survey") as HTMLDivElement;
const segments = window.location.pathname.split("/").filter(Boolean);
const projectName = segments[1];

let surveyId: number;
let questionsArray: Question[];

let serverAnswers: Record<number, string> = {};

let activeQuestionId: number | null = null;

let activeInput: HTMLInputElement;
let surveyDone = false;
let isSending = false;

let currentControlRef: {
    type: 0 | 1 | 2;
    container: HTMLDivElement;
    buttons?: HTMLButtonElement[];
    checkboxes?: HTMLInputElement[];
    confirmBtn?: HTMLButtonElement;
    slider?: HTMLInputElement;
    sliderConfirmBtn?: HTMLButtonElement;
    getValue: () => string;
    disable: () => void;
    enable: () => void;
} | null;

// -- entry point --
export function handelChat(questions: Question[], id: number) {
    surveyId = id;
    questionsArray = questions;
    createChatOmgeving();
}

function createChatOmgeving() {
    const wrapper = document.createElement("div") as HTMLDivElement;
    wrapper.className = "flex flex-col h-[70vh] max-w-2xl mx-auto border border-base-300 rounded-xl shadow bg-base-200";

    const chatBox = document.createElement("div");
    chatBox.className = "flex-1 overflow-y-auto p-4 space-y-4";

    const inputRow = document.createElement("div");
    inputRow.className = "flex gap-2 p-4 border-t border-base-300 bg-base-100";

    const input = document.createElement("input");
    input.type = "text";
    input.placeholder = "Type your answer ...";
    input.className = "input flex-1";
    input.disabled = true;
    activeInput = input;

    const sendBtn = document.createElement("button");
    sendBtn.innerText = "Send";
    sendBtn.className = "btn btn-primary";

    sendBtn.addEventListener("click", () => handleTypedSend(chatBox));
    input.addEventListener("keydown", (e) => {
        if (e.key === "Enter") handleTypedSend(chatBox);
    });

    inputRow.appendChild(input);
    inputRow.appendChild(sendBtn);
    wrapper.appendChild(chatBox);
    wrapper.appendChild(inputRow);
    container.appendChild(wrapper);

    const opening = createTypingIndicator();
    chatBox.appendChild(opening);
    startSurvey(chatBox).finally(() => opening.remove());
}

async function startSurvey(chatBox: HTMLDivElement) {
    try {
        const res = await fetch("/api/Chats/start", {
            method: "POST",
            headers: {"Content-Type": "application/json"},
            body: JSON.stringify({projectName, surveyId}),
        });

        if (!res.ok) {
            AppendBotMessage("Failed to start survey. Please refresh and try again.", chatBox);
            return;
        }

        const data: ChatResponse = await res.json();
        applyServerResponse(data, chatBox);
    } catch (e) {
        AppendBotMessage(`Network error: ${(e as Error).message}`, chatBox);
    }
}

async function sendMessage(userText: string, chatBox: HTMLDivElement) {
    if (isSending) return;
    isSending = true;
    activeInput.disabled = true;

    const typing = createTypingIndicator();
    chatBox.appendChild(typing);
    scrollBottom(chatBox);

    try {
        const payload = {
            projectName,
            surveyId,
            userMessage: userText,
            answeredQuestionId: activeQuestionId !== null ? String(activeQuestionId) : null,
        };

        const res = await fetch("/api/Chats/message", {
            method: "POST",
            headers: {"Content-Type": "application/json"},
            body: JSON.stringify(payload),
        });

        typing.remove();

        if (!res.ok) {
            const errorText = await res.text();
            console.error("Response error:", res.status, errorText);
            AppendBotMessage(`Error: ${res.status} - Something went wrong. Please try again`, chatBox);
            activeInput.disabled = false;
            return;
        }

        const data: ChatResponse = await res.json();
        applyServerResponse(data, chatBox);
    } catch (e) {
        typing.remove();
        const errMsg = (e as Error).message;
        console.error("Network error:", errMsg);
        AppendBotMessage(`Network error: ${errMsg}`, chatBox);
        activeInput.disabled = false;
    } finally {
        isSending = false;
    }
}

// BUG FIX: was missing the sendMessage() call after appending the user message
function handleTypedSend(chatBox: HTMLDivElement) {
    const text = activeInput.value.trim();
    if (!text || surveyDone || isSending) {
        shakeInput();
        return;
    }

    currentControlRef?.disable();

    appendUserMessage(text, chatBox);
    activeInput.value = "";
    activeInput.disabled = true;

    sendMessage(text, chatBox);
}

// BUG FIX: was missing closing } so applyServerResponse was nested inside renderQuestion
function renderQuestion(question: Question, chatBox: HTMLDivElement) {
    // BUG FIX: createBotMessage does not exist, AppendBotMessage is the correct function
    AppendBotMessage(question.questionTitle, chatBox);

    if (question.images?.length) {
        const gallery = document.createElement("div");
        gallery.className = "question-image-gallery question-image-gallery--chat";
        question.images.forEach(img => {
            const el = document.createElement("img");
            el.src = img.url;
            el.alt = img.altText ?? "";
            el.className = "question-image";
            gallery.appendChild(el);
        });
        chatBox.appendChild(gallery);
    }

    activeInput.disabled = true;
}

function applyServerResponse(data: ChatResponse, chatBox: HTMLDivElement) {
    serverAnswers = data.answers ?? {};

    AppendBotMessage(data.reply, chatBox);

    if (data.done) {
        surveyDone = true;
        activeInput.disabled = true;
        finishSurvey(chatBox);
        return;
    }

    if (data.questionId && data.questionId !== "done") {
        const qId = parseInt(data.questionId, 10);
        const question = questionsArray.find((q) => q.id === qId);

        if (!question) {
            activeInput.disabled = false;
            activeInput.focus();
            return;
        }

        activeQuestionId = qId;
        renderQuestion(question, chatBox);
        renderControls(question, chatBox);
        scrollBottom(chatBox);
        return;
    }

    activeInput.disabled = false;
    activeInput.focus();
}

function renderControls(question: Question, chatBox: HTMLDivElement) {
    currentControlRef = null;

    switch (question.type) {
        case 0:
            renderSingleChoice(question, chatBox);
            break;
        case 1:
            renderMultipleChoice(question, chatBox);
            break;
        case 2:
            renderRange(question, chatBox);
            break;
        case 3:
        default:
            activeInput.placeholder = "Type your answer ...";
            activeInput.disabled = false;
            activeInput.focus();
            break;
    }
}

function renderSingleChoice(question: Question, chatBox: HTMLDivElement) {
    const opts = question.options ?? [];

    const wrapper = document.createElement("div");
    wrapper.className = "flex flex-wrap gap-2 mt-2";

    if (opts.length > 0) {
        const hint = document.createElement("div");
        hint.className = "w-full text-xs text-base-content/50 mb-1";
        hint.textContent = "Click an option or type your answer below";
        wrapper.append(hint);
    }

    const buttons: HTMLButtonElement[] = [];

    opts.forEach(opt => {
        const btn = document.createElement("button");
        btn.className = "btn btn-outline btn-primary btn-sm";
        btn.textContent = opt.value;

        if (serverAnswers[question.id] === opt.value) {
            btn.classList.add("btn-active");
        }

        btn.onclick = () => {
            if (isSending) return;
            buttons.forEach(b => b.disabled = true);
            activeInput.disabled = true;
            appendUserMessage(opt.value, chatBox);
            sendMessage(opt.value, chatBox);
        };

        buttons.push(btn);
        wrapper.appendChild(btn);
    });

    chatBox.appendChild(wrapper);

    currentControlRef = {
        type: 0,
        container: wrapper,
        buttons,
        getValue: () => buttons.find(b => b.classList.contains("btn-active"))?.textContent ?? "",
        disable: () => buttons.forEach(b => b.disabled = true),
        enable: () => buttons.forEach(b => b.disabled = false),
    };

    activeInput.placeholder = "or type your answer ...";
    activeInput.disabled = false;
    activeInput.focus();
}

function renderMultipleChoice(question: Question, chatBox: HTMLDivElement) {
    const opts = question.options ?? [];

    const wrapper = document.createElement("div");
    wrapper.className = "flex flex-col gap-2 mt-2";

    const selected: string[] = [];
    const checkboxes: HTMLInputElement[] = [];

    if (opts.length === 0) {
        const hint = document.createElement("div");
        hint.className = "text-xs text-base-content/50 mb-1";
        hint.textContent = "Select options below and confirm, or type your answer:";
        wrapper.append(hint);
    }

    const existingAnswer = serverAnswers[question.id];
    const existingValues = existingAnswer ? existingAnswer.split("|") : [];

    opts.forEach(opt => {
        const label = document.createElement("label");
        label.className = "survey-option flex items-center gap-2 cursor-pointer";

        const cb = document.createElement("input");
        cb.type = "checkbox";
        cb.value = opt.value;
        cb.className = "checkbox checkbox-primary";

        if (existingValues.includes(opt.value)) {
            cb.checked = true;
            selected.push(opt.value);
        }

        cb.onchange = () => {
            if (cb.checked) {
                selected.push(opt.value);
            } else {
                const index = selected.indexOf(opt.value);
                if (index > -1) selected.splice(index, 1);
            }
        };

        checkboxes.push(cb);
        label.appendChild(cb);
        label.append(` ${opt.value}`);
        wrapper.appendChild(label);
    });

    const confirmBtn = document.createElement("button");
    confirmBtn.className = "btn btn-primary btn-sm mt-2";
    confirmBtn.textContent = "Confirm selection";

    confirmBtn.onclick = () => {
        if (selected.length === 0 || isSending) return;
        confirmBtn.disabled = true;
        checkboxes.forEach(cb => cb.disabled = true);
        activeInput.disabled = true;

        const summary = selected.join(", ");
        const stored = selected.join("|");

        appendUserMessage(summary, chatBox);
        sendMessage(stored, chatBox);
    };

    wrapper.appendChild(confirmBtn);
    chatBox.appendChild(wrapper);

    currentControlRef = {
        type: 1,
        container: wrapper,
        checkboxes,
        confirmBtn,
        getValue: () => selected.join("|"),
        disable: () => {
            checkboxes.forEach(cb => cb.disabled = true);
            confirmBtn.disabled = true;
        },
        enable: () => {
            checkboxes.forEach(cb => cb.disabled = false);
            confirmBtn.disabled = false;
        },
    };

    activeInput.placeholder = "... or describe your answer in your own words";
    activeInput.disabled = false;
    activeInput.focus();
}

function renderRange(question: Question, chatBox: HTMLDivElement) {
    const minText = question.options?.[0]?.value ?? "Low";
    const maxText = question.options?.[1]?.value ?? "High";

    const getDynamicLabel = (v: number) => (v <= 3)
        ? minText : v <= 7
            ? "On average" : maxText;

    const wrapper = document.createElement("div");
    wrapper.className = "survey-option flex flex-col gap-2 mt-2";

    const hint = document.createElement("div");
    hint.className = "text-xs text-base-content/50";
    // BUG FIX: range is 1-10 not 0-10
    hint.textContent = "Optional slider (1-10), or just type your answer below:";
    wrapper.append(hint);

    const valueLabel = document.createElement("div");
    valueLabel.className = "font-medium text-sm";

    const slider = document.createElement("input");
    slider.type = "range";
    // BUG FIX: min was 0, must be 1
    slider.min = "1";
    slider.max = "10";
    slider.step = "1";
    slider.className = "range range-primary w-full";
    slider.value = serverAnswers[question.id] ?? "5";

    const updateLabel = () => {
        const val = Number(slider.value);
        valueLabel.textContent = `${val} - ${getDynamicLabel(val)}`;
    };
    updateLabel();
    slider.addEventListener("input", updateLabel);

    // BUG FIX: labels were appended before the slider, now after so they sit on the outer edges below it
    const labelsRow = document.createElement("div");
    labelsRow.className = "flex justify-between text-xs text-base-content/60";
    const minLabel = document.createElement("span");
    minLabel.textContent = minText;
    const maxLabel = document.createElement("span");
    maxLabel.textContent = maxText;
    labelsRow.appendChild(minLabel);
    labelsRow.appendChild(maxLabel);

    const confirmBtn = document.createElement("button");
    confirmBtn.className = "btn btn-outline btn-sm mt-1";
    confirmBtn.textContent = "Use slider value";

    confirmBtn.onclick = () => {
        if (isSending) return;
        confirmBtn.disabled = true;
        slider.disabled = true;
        activeInput.disabled = true;

        const val = slider.value;
        const summary = `${val} - ${getDynamicLabel(Number(val))}`;
        appendUserMessage(summary, chatBox);
        sendMessage(val, chatBox);
    };

    // Order: current value label → slider → min/max labels below → confirm button
    wrapper.appendChild(valueLabel);
    wrapper.appendChild(slider);
    wrapper.appendChild(labelsRow);
    wrapper.appendChild(confirmBtn);
    chatBox.appendChild(wrapper);

    currentControlRef = {
        type: 2,
        container: wrapper,
        sliderConfirmBtn: confirmBtn,
        getValue: () => slider.value,
        disable: () => {
            slider.disabled = true;
            confirmBtn.disabled = true;
        },
        enable: () => {
            slider.disabled = false;
            confirmBtn.disabled = false;
        },
    };

    activeInput.placeholder = "Type your answer, e.g., \"around a 7\" or \"5\"";
    activeInput.disabled = false;
    activeInput.focus();
}

async function finishSurvey(chatBox: HTMLDivElement) {
    const msgDiv = document.createElement("div");
    msgDiv.className = "text-center p-4 font-medium";
    msgDiv.textContent = "Survey complete! Redirecting...";
    chatBox.appendChild(msgDiv);

    try {
        const res = await fetch(
            `/api/Chats/answers?projectName=${encodeURIComponent(projectName)}&surveyId=${surveyId}`);
        if (res.ok) serverAnswers = await res.json();
    } catch (_) {}

    const answers: Answer[] = Object.entries(serverAnswers).map(([questionId, value]) => ({
        questionId: parseInt(questionId, 10),
        value,
    }));

    setTimeout(async () => {
        if (questionsArray[0]?.optIn) {
            handelOptIn(answers);
        } else {
            postAnswers(answers);
        }

        await fetch(
            `/api/Chats/session?projectName=${encodeURIComponent(projectName)}&surveyId=${surveyId}`,
            {method: "DELETE"}
        ).catch(() => {});
    }, 1800);
}

function appendUserMessage(text: string, chatBox: HTMLDivElement) {
    const row = document.createElement("div") as HTMLDivElement;
    row.className = "chat chat-end";

    const bubble = document.createElement("div") as HTMLDivElement;
    bubble.className = "chat-bubble chat-bubble-primary px-4 py-2 leading-normal not-prose max-w-[85%]";
    bubble.innerText = text;
    row.appendChild(bubble);
    chatBox.appendChild(row);
    scrollBottom(chatBox);
}

function AppendBotMessage(text: string, chatBox: HTMLDivElement) {
    const row = document.createElement("div") as HTMLDivElement;
    row.className = "chat chat-start";

    const bubble = document.createElement("div") as HTMLDivElement;
    bubble.className = "chat-bubble chat-bubble-accent px-4 py-2 leading-normal not-prose max-w-[85%]";
    bubble.innerText = text;
    row.appendChild(bubble);
    chatBox.appendChild(row);
    scrollBottom(chatBox);
}

function createTypingIndicator(): HTMLDivElement {
    const row = document.createElement("div");
    row.className = "chat chat-start typing-wrapper";

    const bubble = document.createElement("div");
    bubble.className = "chat-bubble flex gap-1 items-center";

    for (let i = 0; i < 3; i++) {
        const dot = document.createElement("span");
        dot.className = "typing-dot";
        bubble.appendChild(dot);
    }

    row.appendChild(bubble);
    return row as HTMLDivElement;
}

function shakeInput() {
    activeInput.classList.add("input-error");
    setTimeout(() => {
        activeInput.classList.remove("input-error");
    }, 300);
}

function scrollBottom(container: HTMLDivElement) {
    container.scrollTop = container.scrollHeight;
}