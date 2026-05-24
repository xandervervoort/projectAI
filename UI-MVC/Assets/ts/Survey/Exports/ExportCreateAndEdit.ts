import {
    AnswerPostQuestion,
    QuestionOption,
    QuestionOptionToCreate,
    QuestionToCreateTestMetEdit
} from "../../Interfaces";

const popUp = document.getElementById("popUp") as HTMLDialogElement

export function updateDeleteButtons(card: HTMLDivElement) {
    const options = card.querySelectorAll<HTMLDivElement>(".survey-option");
    const deleteButtons = card.querySelectorAll<HTMLButtonElement>(".delete-option");

    deleteButtons.forEach(btn => {
        btn.disabled = options.length <= 2;
    });
}

export function addSingleChoiceOption(card: HTMLDivElement, addBTN: HTMLButtonElement) {
    const questionNumber = card.dataset.questionId;

    const option = document.createElement("div") as HTMLDivElement;
    option.classList = "survey-option flex items-center gap-2";

    const input = document.createElement("input") as HTMLInputElement;
    input.type = "radio"
    input.name = `question-${questionNumber}`;

    const text = document.createElement("input") as HTMLInputElement;
    text.className = "flex-1 choice input";
    text.placeholder = "Give a possible answer";

    const deleteOptionBTN = document.createElement("button");
    deleteOptionBTN.className = "btn btn-xs btn-error delete-option disabled:opacity-50 disabled:cursor-not-allowed";
    deleteOptionBTN.innerText = "X";

    deleteOptionBTN.addEventListener("click", () => {
        option.remove();
        updateDeleteButtons(card);
    });

    option.append(input, text, deleteOptionBTN);
    card.insertBefore(option, addBTN)
    updateDeleteButtons(card);
}

export function addMultipleChoiceOption(card: HTMLDivElement, addBTN: HTMLButtonElement) {
    const numberOfOptions = card.querySelectorAll("input[type=checkbox]").length;
    const questionNumber = card.dataset.questionId;

    const optie = document.createElement("div");
    optie.className = "survey-option flex items-center gap-2";

    const input = document.createElement("input");
    input.type = "checkbox";
    input.name = `question-${questionNumber}`;
    input.id = `question-${questionNumber}-number-${numberOfOptions}`;

    const text = document.createElement("input") as HTMLInputElement;
    text.className = "flex-1 choice input";
    text.placeholder = "Give a possible answer";

    const deleteOptionBTN = document.createElement("button");
    deleteOptionBTN.className =
        "btn btn-xs btn-error delete-option disabled:opacity-50 disabled:cursor-not-allowed";
    deleteOptionBTN.innerText = "X";

    deleteOptionBTN.addEventListener("click", () => {
        optie.remove();
        updateDeleteButtons(card);
    });

    optie.append(input, text, deleteOptionBTN);

    card.insertBefore(optie, addBTN);

    updateDeleteButtons(card);
}

export async function postQuestions(questions: HTMLDivElement[], surveyId: number) {
    const Questions: QuestionToCreateTestMetEdit[] = []

    questions.forEach((question, index) => {
        const questionTitle = question.querySelector(".question-title") as HTMLInputElement
        Questions.push({
            Type: question.dataset.questionType!,
            QuestionTitle: questionTitle.value,
            IsRequired: true,
            SurveyId: surveyId,
            ClientId: `client-${index}`,
        });
    })

    const response = await fetch("/api/questions", {
        method: "POST",
        headers: {"Content-Type": "application/json"},
        body: JSON.stringify({Questions}),
    })

    if (response.status !== 201) {
        console.error(`somthing went wrong: ${response}`);
        return
    }

    const data: AnswerPostQuestion[] = await response.json();
    
    postOptions(questions, data)
}

async function postOptions(questions: HTMLDivElement[], data: AnswerPostQuestion[]) {
    const clienMap = new Map<string, number>()
    const types = ["SingleChoice", "MultipleChoice", "Range"]
    const options : QuestionOptionToCreate[] = []
    
    data.forEach((response: AnswerPostQuestion) => {
            clienMap.set(response.clientId, response.id);
        }
    );
    
    questions.forEach((card, index) => {
        const questionType = card.dataset.questionType;
        if (!types.includes(questionType)) return;
        const questionId = clienMap.get(`client-${index}`)
        if (!questionId) return
    
        
        if (questionType != "Range") {
            const cardOptions = card.querySelectorAll<HTMLInputElement>(".choice")

            cardOptions.forEach(option => {
                if (!option.value.trim()) return
                options.push({
                    QuestionId: questionId,
                    Value: option.value,
                })
            })
        } else {
            const maxLabel = card.querySelector(".max-label") as HTMLInputElement;
            const minLabel = card.querySelector(".min-label") as HTMLInputElement;

            if (!maxLabel.value.trim()) return
            if (!minLabel.value.trim()) return

            options.push({
                QuestionId: questionId,
                Value: maxLabel.value,
            })

            options.push({
                QuestionId: questionId,
                Value: minLabel.value,
            })
        }

    })
    
    if (options.length > 0) {
        const response = await fetch(`/api/Options`, {
            method: "POST",
            headers: {"Content-Type": "application/json"},
            body: JSON.stringify({options}),
        })
        
        if (response.status !== 201) {
            console.error(`somthing went wrong: ${response}`);
            return
        }
        
        console.log("sucseeded")
    }

    for (let index = 0; index < questions.length; index++) {
        const card = questions[index];
        const questionId = clienMap.get(`client-${index}`);
        if (!questionId) continue;

        const fileInput = card.querySelector("input[type='file']") as HTMLInputElement;
        if (!fileInput?.files?.length) continue;

        const formData = new FormData();
        Array.from(fileInput.files).forEach(f => formData.append("images", f));

        await fetch(`/api/Questions/${questionId}/images`, {
            method: "POST",
            body: formData
        });
    }
    
    const path = window.location.pathname
    const segments = path.split('/').filter(seg => seg !== '')
    const projectName = segments[1]
    window.location.replace(`/Project/Admin/${projectName}`)
}

export function initCreateAndEdit() {
    const acceptBtn = document.getElementById("accept-choice") as HTMLButtonElement;
    document.getElementById("add-btn").addEventListener("click", () => {
        showPopUp()
    });
    document.querySelectorAll(".options").forEach(radio => {
        radio.addEventListener("change", () => unlockConfirm(acceptBtn))
    });
    document.getElementById("closePopUp").addEventListener("click", (e) => {
        closePopUp(e)
    })
    acceptBtn.addEventListener("click", (e) => {
        resetPopUp(e)
    })
}

function unlockConfirm(btn: HTMLButtonElement) {
    btn.disabled = false;
}

function showPopUp() {
    popUp.showModal()
}

function closePopUp(e: PointerEvent) {
    e.stopPropagation()
    popUp.close()
}

function resetPopUp(e: PointerEvent) {
    const checkRadio = document.querySelector(".options:checked") as HTMLInputElement;
    checkRadio.checked = false;
    closePopUp(e)
    handelQuestionType(checkRadio.value)
}

function handelQuestionType(value: string) {
    const addBtn = document.getElementById("add-btn") as HTMLButtonElement;
    const QuestionToAddDiv = document.getElementById("add-questions") as HTMLDivElement;
    const exsistingQuestions = document.querySelectorAll<HTMLDivElement>("#add-questions .survey-question")
    let higestNr = 0
    exsistingQuestions.forEach(question => {
        if (Number(question.dataset.questionId) > higestNr) {
            higestNr = Number(question.dataset.questionId);
        }
    })

    const card = document.createElement('div') as HTMLDivElement;
    card.classList.add('survey-question');
    QuestionToAddDiv.insertBefore(card, addBtn);

    card.dataset.questionId = (++higestNr).toString()
    card.dataset.questionType = value

    const deleteQuestionBTN = document.createElement("button");
    deleteQuestionBTN.className = "btn btn-sm btn-error";
    deleteQuestionBTN.innerText = "Delete Question";
    deleteQuestionBTN.addEventListener("click", () => {
        card.remove();
    });
    card.appendChild(deleteQuestionBTN);

    const QuestionTitle = document.createElement("input") as HTMLInputElement;
    QuestionTitle.classList = "text-center w-full question-title input";
    QuestionTitle.placeholder = "Fill the question in here please"
    card.appendChild(QuestionTitle);

    switch (value) {
        case "SingleChoice":
            singleChoice(card);
            break;
        case "MultipleChoice":
            multipleChoice(card);
            break;
        case "Range":
            scale(card);
            break;
        case "Open":
            addImageUploadToCard(card);
            break;
        default:
            console.error("wrong question type " + value);
    }
}

function singleChoice(card: HTMLDivElement) {
    for (let i = 0; i < 2; i++) {
        const optie = document.createElement("div") as HTMLDivElement;
        optie.classList = "survey-option flex items-center gap-2";

        const input = document.createElement("input") as HTMLInputElement;
        input.type = "radio"
        input.name = `question-${card.dataset.questionId}`;

        const text = document.createElement("input") as HTMLInputElement;
        text.className = "flex-1 choice input";
        text.placeholder = "Give a possible answer";

        const deleteOptionBTN = document.createElement("button");
        deleteOptionBTN.className = "btn btn-xs btn-error delete-option disabled:opacity-50 disabled:cursor-not-allowed";
        deleteOptionBTN.innerText = "X";

        deleteOptionBTN.addEventListener("click", () => {
            optie.remove();
            updateDeleteButtons(card);
        });

        optie.append(input, text, deleteOptionBTN);
        card.appendChild(optie);
    }
    updateDeleteButtons(card);

    const addOptionBTN = document.createElement("button") as HTMLButtonElement;
    addOptionBTN.classList = "btn btn-sm btn-primary";
    addOptionBTN.innerText = "Add Option";
    addOptionBTN.addEventListener("click", e => {
        addSingleChoiceOption(card, addOptionBTN)
    })

    card.appendChild(addOptionBTN);
    addImageUploadToCard(card);
}

function multipleChoice(card: HTMLDivElement) {
    for (let i = 0; i < 2; i++) {
        const optie = document.createElement("div");
        optie.className = "survey-option flex items-center gap-2";

        const input = document.createElement("input");
        input.type = "checkbox";
        input.name = `question-${card.dataset.questionId}`;

        const text = document.createElement("input") as HTMLInputElement;
        text.className = "flex-1 choice input";
        text.placeholder = "Give a possible answer";

        const deleteOptionBTN = document.createElement("button");
        deleteOptionBTN.className =
            "btn btn-xs btn-error delete-option disabled:opacity-50 disabled:cursor-not-allowed";
        deleteOptionBTN.innerText = "X";

        deleteOptionBTN.addEventListener("click", () => {
            optie.remove();
            updateDeleteButtons(card);
        });

        optie.append(input, text, deleteOptionBTN);
        card.appendChild(optie);
    }

    updateDeleteButtons(card);

    const addOptionBTN = document.createElement("button");
    addOptionBTN.className = "btn btn-sm btn-primary";
    addOptionBTN.innerText = "Add Option";

    addOptionBTN.addEventListener("click", () => {
        addMultipleChoiceOption(card, addOptionBTN);
    });

    card.appendChild(addOptionBTN);
    addImageUploadToCard(card);
}

function scale(card: HTMLDivElement) {
    const wrapper = document.createElement("div");
    wrapper.className = "survey-option slider-wrapper";

    const minLabel = document.createElement("input");
    minLabel.className = "min-label input";
    minLabel.type = "text";
    minLabel.placeholder = "Min label (Bad)";

    const maxLabel = document.createElement("input");
    maxLabel.className = "max-label input";
    maxLabel.type = "text";
    maxLabel.placeholder = "Max label (Good)";

    const slider = document.createElement("input");
    slider.type = "range";
    slider.min = "1";
    slider.max = "10";
    slider.value = "0";
    slider.className = "range range-primary";

    const valueLabel = document.createElement("div");
    valueLabel.className = "value-label";
    valueLabel.innerText = "Value: 1";

    slider.addEventListener("input", () => {
        valueLabel.innerText = `Value: ${slider.value}`;
    });

    const labels = document.createElement("div");
    labels.className = "slider-labels";

    labels.append(minLabel, maxLabel);

    wrapper.append(
        valueLabel,
        labels,
        slider
    );

    card.appendChild(wrapper);
    addImageUploadToCard(card);
}

export function deleteAllSurveyQuestionsDom(){
    const qusetionsDiv = document.getElementById("add-questions") as HTMLDivElement;
    const cards = qusetionsDiv.querySelectorAll<HTMLDivElement>(".survey-question");
    
    cards.forEach(card => {
        card.remove();
    })
}

export function addImageUploadToCard(card: HTMLDivElement) {
    const input = document.createElement("input");
    input.type = "file";
    input.accept = "image/*";
    input.multiple = true;
    input.hidden = true;

    const btn = document.createElement("button");
    btn.className = "btn btn-sm btn-outline mt-2";
    btn.textContent = "📷 Add images";
    btn.type = "button";

    const preview = document.createElement("div");
    preview.className = "question-image-gallery question-image-gallery--scroll mt-2";

    btn.addEventListener("click", () => input.click());

    input.addEventListener("change", () => {
        preview.innerHTML = "";
        Array.from(input.files ?? []).forEach(file => {
            const reader = new FileReader();
            reader.onload = e => {
                const img = document.createElement("img");
                img.src = e.target?.result as string;
                img.className = "question-image";
                preview.appendChild(img);
            };
            reader.readAsDataURL(file);
        });
    });

    card.dataset.hasImageUpload = "true";
    card.appendChild(btn);
    card.appendChild(input);
    card.appendChild(preview);
}