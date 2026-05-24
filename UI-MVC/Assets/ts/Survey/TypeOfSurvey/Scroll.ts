import {Answer, Question} from "../../Interfaces";
import {handelOptIn, postAnswers} from "../Exports/ExportChatAndScroll";

const container = document.getElementById("Survey") as HTMLElement
const submitDiv = document.getElementById("submitBTN") as HTMLDivElement
const submitBtn = document.createElement("button") as HTMLButtonElement
let questionsArray: Question[] = [];

export function handelScroll(questions: Question[]){
    submitBtn.type = "button";
    submitBtn.className = "btn locked btn-primary";
    submitBtn.disabled = true;
    submitBtn.innerText = "Submit";
    submitBtn.addEventListener("click", submit_survey)
    submitDiv.appendChild(submitBtn)
    
    questionsArray = questions
    
    renderQuestions(questions);
}

function renderQuestions(questions: Question[]): void {
    questions.forEach((question, index) => {
        const isLocked = index !== 0;

        const div = document.createElement("div");
        div.className = "survey-question";
        div.dataset.index = index.toString();

        setLockedState(div, isLocked);

        const label = document.createElement("label");
        label.textContent = question.questionTitle;
        div.appendChild(label);

        if (question.images?.length) {
            const gallery = document.createElement("div");
            gallery.className = "question-image-gallery question-image-gallery--scroll";
            question.images.forEach(img => {
                const el = document.createElement("img");
                el.src = img.url;
                el.alt = img.altText ?? "";
                el.className = "question-image";
                gallery.appendChild(el);
            });
            div.appendChild(gallery);
        }

        renderQuestionContent(question, div, index);

        container.appendChild(div);
    });
}

function renderQuestionContent(question: Question, div: HTMLElement, index: number) {
    const locked = index !== 0;

    switch (question.type) {
        case 0:
            renderRadio(question, div, locked, index);
            break;
        case 1:
            renderCheckbox(question, div, locked, index);
            break;
        case 2:
            renderRange(question, div, locked, index);
            break;
        case 3:
            renderText(question, div, locked, index);
            break;
    }
}

function renderRadio(question: Question, div: HTMLElement, locked: boolean, index: number) {
    let count = 1;

    question.options.forEach(option => {
        const wrapper = document.createElement("div");
        wrapper.className = "survey-option flex items-center gap-2";

        const radio = document.createElement("input");
        radio.type = "radio";
        radio.name = `question-${question.id}`;
        radio.value = option.value;
        radio.id = `question-${question.id}-${count}`;
        radio.disabled = locked;

        radio.addEventListener("change", () => unlockNext(index));

        const text = document.createElement("label");
        text.textContent = option.value;
        text.htmlFor = radio.id;

        wrapper.appendChild(radio);
        wrapper.appendChild(text);
        div.appendChild(wrapper);

        count++;
    });
}

function renderCheckbox(question: Question, div: HTMLElement, locked: boolean, index: number) {
    let count = 1;

    question.options.forEach(option => {
        const wrapper = document.createElement("div");
        wrapper.className = "survey-option flex items-center gap-2";

        const check = document.createElement("input");
        check.type = "checkbox";
        check.name = `question-${question.id}`;
        check.value = option.value;
        check.id = `question-${question.id}-${count}`;
        check.disabled = locked;

        check.addEventListener("change", () => unlockNext(index));

        const text = document.createElement("label");
        text.textContent = option.value;
        text.htmlFor = check.id;

        wrapper.appendChild(check);
        wrapper.appendChild(text);
        div.appendChild(wrapper);

        count++;
    });
}

function renderText(question: Question, div: HTMLElement, locked: boolean, index: number) {
    const input = document.createElement("input");
    input.type = "text";
    input.className = "answer-input w-full border p-2 mb-4";
    input.name = `question-${question.id}`;
    input.disabled = locked;

    input.addEventListener("input", () => unlockNext(index));

    div.appendChild(input);
}

function renderRange(question: Question, div: HTMLElement, locked: boolean, index: number) {
    const wrapper = document.createElement("div");
    wrapper.className = "survey-option slider-wrapper";

    const slider = document.createElement("input");
    slider.type = "range";
    slider.min = "0";
    slider.max = "10";
    slider.step = "1";
    slider.value = "5";
    slider.name = `question-${question.id}`;
    slider.className = "range range-primary";
    slider.disabled = locked;

    const minText = question.options[1].value;
    const maxText = question.options[0].value;

    const label = document.createElement("div");
    label.className = "value-label";

    const getLabel = (v: number) =>
        v <= 3 ? minText : v <= 7 ? "On average" : maxText;

    const update = () => {
        const v = Number(slider.value);
        label.textContent = `${v} - ${getLabel(v)}`;
    };

    update();

    slider.addEventListener("input", update);
    slider.addEventListener("change", () => unlockNext(index));

    const labels = document.createElement("div");
    labels.className = "slider-labels";

    const min = document.createElement("span");
    min.textContent = minText;

    const max = document.createElement("span");
    max.textContent = maxText;

    labels.appendChild(min);
    labels.appendChild(max);

    wrapper.appendChild(label);
    wrapper.appendChild(slider);
    wrapper.appendChild(labels);

    div.appendChild(wrapper);
}

function unlockNext(index: number): void {
    const next = document.querySelector(
        `.survey-question[data-index="${index + 1}"]`
    ) as HTMLElement | null

    if (!next) {
        submitBtn.classList.remove("locked")
        submitBtn.disabled = false
        return
    }

    next.classList.remove("locked")
    next.style.display = ""

    const inputs = next.querySelectorAll("input")
    inputs.forEach(i => {
        (i as HTMLInputElement).disabled = false
    })

    next.scrollIntoView({ behavior: "smooth", block: "center" })
}

async function submit_survey() {
    const given_answers: Answer[] = []
    const questions = document.querySelectorAll(".survey-question")

    questions.forEach(question => {
        const textInput = question.querySelector("input[type='text']") as HTMLInputElement
        const radioInput = question.querySelector("input[type='radio']:checked") as HTMLInputElement
        const checkboxInput = question.querySelectorAll("input[type='checkbox']:checked")
        const rangeInput = question.querySelector("input[type='range']") as HTMLInputElement

        if (textInput) {
            const questionId = Number(textInput.getAttribute("name")?.replace("question-", ""))
            given_answers.push({ questionId: questionId, value: textInput.value })
        }

        if (radioInput) {
            const questionId = Number(radioInput.getAttribute("name")?.replace("question-", ""))
            given_answers.push({ questionId: questionId, value: radioInput.value })
        }

        if (rangeInput) {
            const questionId = Number(rangeInput.getAttribute("name")?.replace("question-", ""))
            given_answers.push({ questionId: questionId, value: rangeInput.value })
        }

        if (checkboxInput.length > 0) {
            checkboxInput.forEach((e) => {
                const input = e as HTMLInputElement;
                const questionId = Number(input.getAttribute("name")?.replace("question-", ""))
                given_answers.push({ questionId: questionId, value: input.value })
            })
        }
    })
    if (questionsArray[0].optIn){
        handelOptIn(given_answers)
    } else {
        postAnswers(given_answers)
    }
}

function setLockedState(el: HTMLElement, locked: boolean) {
    if (locked) {
        el.classList.add("locked");
        el.style.display = "none";
    } else {
        el.classList.remove("locked");
        el.style.display = "";
    }
}