import {
    PutOption,
    PutQuestion,
    PutSurvey,
    Question,
    QuestionOptionToCreate,
    QuestionTypeString,
    Survey
} from "../Interfaces";
import {
    addImageUploadToCard,
    addMultipleChoiceOption,
    addSingleChoiceOption, deleteAllSurveyQuestionsDom, initCreateAndEdit, postQuestions,
    updateDeleteButtons
} from "./Exports/ExportCreateAndEdit";


const path = window.location.pathname
const segments = path.split('/').filter(seg => seg !== '')
const projectName = segments[1]
const backBtn = document.getElementById("BackButton") as HTMLButtonElement
const questionsContainer = document.getElementById("add-questions") as HTMLDivElement
const addBtn = document.getElementById("add-btn") as HTMLButtonElement

function init() {
    backBtn.addEventListener("click", () => {
        back()
    })
    fetchSurvey()
    initCreateAndEdit()
}

function setFormAndOptIn(data: Survey) {
    const formInputs = document.querySelectorAll<HTMLInputElement>("input[name=survey-vorm]")
    const optIn = document.getElementById("survey-opt-in") as HTMLInputElement

    optIn.checked = data.optIn

    formInputs.forEach(input => {
        input.checked = input.value.toLowerCase() === data.type.toLowerCase();
    });
}

function back() {
    window.location.replace(`/Project/Admin/${projectName}`)
}

async function fetchSurvey() {
    const response = await fetch(`/api/Surveys/${projectName}/survey`, {
        method: 'GET',
        headers: {"accept": "application/json"},
    })

    if (!response.ok) console.error(response.text())

    const data: Survey = await response.json()
    setFormAndOptIn(data)
    data.questions.forEach(question => {
        typeHandler(question)
    })
    document.getElementById("ResetBtn").addEventListener("click", () => {
        deleteAllQuestion(data)
    })
    document.getElementById("PutSurvey").addEventListener("click", () => {
        putSurvey(data)
    })
}

function typeHandler(question: QuestionTypeString) {
    const card = document.createElement('div') as HTMLDivElement;
    card.classList.add('survey-question');

    questionsContainer.insertBefore(card, addBtn);

    const deleteQuestionBTN = document.createElement("button");
    deleteQuestionBTN.className = "btn btn-sm btn-error";
    deleteQuestionBTN.innerText = "Delete Question";
    deleteQuestionBTN.addEventListener("click", () => {
        deleteQuestion(card)
    });
    card.appendChild(deleteQuestionBTN);

    const QuestionTitle = document.createElement("input") as HTMLInputElement;
    QuestionTitle.classList = "text-center w-full question-title input";
    QuestionTitle.value = question.questionTitle
    card.appendChild(QuestionTitle);

    card.dataset.questionId = question.id.toString();
    card.dataset.questionType = question.type;

    switch (question.type) {
        case "SingleChoice":
            loadSingleChoice(card, question);
            break;
        case "MultipleChoice":
            loadMultipleChoice(card, question);
            break;
        case "Range":
            loadScale(card, question);
            break;
        case "Open":
            //heeft geen speciale opmaak maar is ook geen fout vandaar een lege
            break;
        default:
            console.error("wrong question type " + question.type);
    }
    addImageUploadToCard(card);
}

function loadSingleChoice(card: HTMLDivElement, question: QuestionTypeString) {
    question.options.forEach(option => {
        const radioOptionDiv = document.createElement("div") as HTMLDivElement;
        radioOptionDiv.classList = "survey-option flex items-center gap-2";
        radioOptionDiv.dataset.optionId = option.id.toString();

        const input = document.createElement("input") as HTMLInputElement;
        input.type = "radio"
        input.name = `question-${card.dataset.questionId}`;

        const text = document.createElement("input") as HTMLInputElement;
        text.className = "flex-1 choice input";
        text.value = option.value;

        const deleteOptionBTN = document.createElement("button");
        deleteOptionBTN.className = "btn btn-xs btn-error delete-option disabled:opacity-50 disabled:cursor-not-allowed";
        deleteOptionBTN.innerText = "X";

        deleteOptionBTN.addEventListener("click", () => {
            deleteOption(card, radioOptionDiv);
        });

        radioOptionDiv.append(input, text, deleteOptionBTN);
        card.appendChild(radioOptionDiv);
    })
    updateDeleteButtons(card);

    const addOptionBTN = document.createElement("button") as HTMLButtonElement;
    addOptionBTN.classList = "btn btn-sm btn-primary";
    addOptionBTN.innerText = "Add Option";
    addOptionBTN.addEventListener("click", e => {
        addSingleChoiceOption(card, addOptionBTN)
    })

    card.appendChild(addOptionBTN);
}

function loadMultipleChoice(card: HTMLDivElement, question: QuestionTypeString) {
    question.options.forEach(option => {
        const checkboxDiv = document.createElement("div") as HTMLDivElement;
        checkboxDiv.className = "survey-option flex items-center gap-2";
        checkboxDiv.dataset.optionId = option.id.toString();

        const input = document.createElement("input");
        input.type = "checkbox";
        input.name = `question-${card.dataset.questionId}`;

        const text = document.createElement("input") as HTMLInputElement;
        text.className = "flex-1 choice input";
        text.value = option.value;

        const deleteOptionBTN = document.createElement("button");
        deleteOptionBTN.className =
            "btn btn-xs btn-error delete-option disabled:opacity-50 disabled:cursor-not-allowed";
        deleteOptionBTN.innerText = "X";

        deleteOptionBTN.addEventListener("click", () => {
            deleteOption(card, checkboxDiv);
        });

        checkboxDiv.append(input, text, deleteOptionBTN);
        card.appendChild(checkboxDiv);
    })
    updateDeleteButtons(card);

    const addOptionBTN = document.createElement("button");
    addOptionBTN.className = "btn btn-sm btn-primary";
    addOptionBTN.innerText = "Add Option";

    addOptionBTN.addEventListener("click", () => {
        addMultipleChoiceOption(card, addOptionBTN);
    });

    card.appendChild(addOptionBTN);
}

function loadScale(card: HTMLDivElement, question: QuestionTypeString) {
    const wrapper = document.createElement("div");
    wrapper.className = "survey-option slider-wrapper";
    wrapper.dataset.optionIdMin = question.options[1].id.toString();
    wrapper.dataset.optionIdMax = question.options[0].id.toString();

    const minLabel = document.createElement("input");
    minLabel.className = "min-label input";
    minLabel.type = "text";
    minLabel.value = question.options[1].value;

    const maxLabel = document.createElement("input");
    maxLabel.className = "max-label input";
    maxLabel.type = "text";
    maxLabel.value = question.options[0].value;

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
}

async function putSurvey(data: Survey) {
    const surveyType = document.querySelector('input[name="survey-vorm"]:checked') as HTMLInputElement;
    const optIn = document.getElementById("survey-opt-in") as HTMLInputElement;

    const survey: PutSurvey = {
        Type: surveyType.value,
        OptIn: optIn.checked,
    }

    const response = await fetch(`/api/surveys/${data.id}`, {
        method: "PUT",
        headers: {"Content-Type": "application/json",},
        body: JSON.stringify(survey)
    })

    if (response.status !== 204) {
        console.error("someing want wrong " + response.statusText)
        return;
    }
    putQuestions(data)
}

async function putQuestions(data: Survey) {
    const existingIds = new Set(data.questions.map(q => q.id));
    const allQuestion = document.querySelectorAll<HTMLDivElement>("#add-questions .survey-question")
    const questionsToPost: HTMLDivElement[] = []
    const questionsToPut: HTMLDivElement[] = []


    allQuestion.forEach(card => {
        const id = Number(card.dataset.questionId);

        if (existingIds.has(id)) {
            questionsToPut.push(card);
        } else {
            questionsToPost.push(card);
        }
    });

    postQuestions(questionsToPost, data.id)

    const questions: PutQuestion[] = []

    questionsToPut.forEach(question => {
        const questionTitle = question.querySelector(".question-title") as HTMLInputElement
        const putQuestion: PutQuestion = {
            QuestionTitle: questionTitle.value,
            Id: Number(question.dataset.questionId)
        }
        questions.push(putQuestion);
    })

    const response = await fetch(`/api/Questions`, {
        method: "PUT",
        headers: {"Content-Type": "application/json"},
        body: JSON.stringify({questions})
    })

    if (response.status !== 204) {
        console.error("something went wrong " + response.statusText)
        return;
    }

    putOptions(data, questionsToPut)
}

async function putOptions(data: Survey, putQuestions: HTMLDivElement[]) {
    const existingOptions: number[] = []
    const optionsToPut: PutOption[] = []
    const optionsToPost: QuestionOptionToCreate[] = []

    data.questions.forEach(q => {
        q.options.forEach(o => {
            existingOptions.push(o.id)
        })
    })

    putQuestions.forEach(card => {
        const id = Number(card.dataset.questionId);

        if (card.dataset.questionType === "Range") {
            const maxLabel = card.querySelector(".max-label") as HTMLInputElement;
            const minLabel = card.querySelector(".min-label") as HTMLInputElement;
            const wrapper = card.querySelector(".slider-wrapper") as HTMLDivElement;

            optionsToPut.push({
                Id: Number(wrapper.dataset.optionIdMin),
                Value: minLabel.value,
            })

            optionsToPut.push({
                Id: Number(wrapper.dataset.optionIdMax),
                Value: maxLabel.value,
            })
        } else {
            const options = card.querySelectorAll<HTMLDivElement>(".survey-option")

            options.forEach(option => {
                const value = option.querySelector(".choice") as HTMLInputElement;
                if (existingOptions.includes(Number(option.dataset.optionId))) {
                    optionsToPut.push({
                        Id: Number(option.dataset.optionId),
                        Value: value.value.toString(),
                    })
                } else {
                    optionsToPost.push({
                        QuestionId: id,
                        Value: value.value.toString(),
                    })
                }
            })
        }

    })

    if (optionsToPost.length > 0) {
        const response = await fetch(`/api/Options`, {
            method: "POST",
            headers: {"Content-Type": "application/json"},
            body: JSON.stringify({Options: optionsToPost}),
        })

        if (response.status !== 201) {
            console.error(`somthing went wrong: ${response}`);
            return
        }
    }

    if (optionsToPut.length > 0) {
        const response = await fetch(`/api/Options`, {
            method: "PUT",
            headers: {"Content-Type": "application/json"},
            body: JSON.stringify({Options: optionsToPut}),
        })

        if (response.status !== 204) {
            console.error(`somthing went wrong: ${response}`);
            return
        }
    }
    
    const allCards = document.querySelectorAll<HTMLDivElement>("#add-questions .survey-question");
    for (let i = 0; i < allCards.length; i++) {
        const card = allCards[i];
        const questionId = Number(card.dataset.questionId);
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
    window.location.replace(`/Project/Admin/${projectName}`)
}
async function deleteQuestion(card: HTMLDivElement) {
    if (card.dataset.questionType === "Range") {
        await deleteOption(card, null)
    } else {
        const options = Array.from(
            card.querySelectorAll<HTMLDivElement>(".survey-option")
        );
        for (const option of options) {
            await deleteOption(card, option);
        }
    }
    
    const response = await fetch(`/api/Questions/${card.dataset.questionId}`, {
        method: "DELETE",
        headers: {"Content-Type": "application/json"},
    })
    
    if (response.status !== 204) {
        console.error(`somthing went wrong: ${response}`);
        return
    }

    card.remove();
}

async function deleteOption(card: HTMLDivElement, divToDelete: HTMLDivElement) {
    let optionId: number[] = [];
    if (card.dataset.questionType === "Range") {
        const wrapper = card.querySelector(".slider-wrapper") as HTMLDivElement;
        optionId[0] = Number(wrapper.dataset.optionIdMin);
        optionId[1] = Number(wrapper.dataset.optionIdMax)
    } else {
        optionId[0] = Number(divToDelete.dataset.optionId);
    }

    for (const id of optionId) {
        const response = await fetch(`/api/options/${id}`, {
            method: "DELETE"
        });

        if (response.status !== 204) {
            console.error(await response.text());
            return;
        }
    }
    
    if (divToDelete){
        divToDelete.remove();
        updateDeleteButtons(card);
    }
}

function deleteAllQuestion(data: Survey){
    const existingIds = new Set(data.questions.map(q => q.id));
    const allQuestion = document.querySelectorAll<HTMLDivElement>("#add-questions .survey-question")
    const questionsToDeleteFromDb: HTMLDivElement[] = []


    allQuestion.forEach(card => {
        const id = Number(card.dataset.questionId);

        if (existingIds.has(id)) {
            questionsToDeleteFromDb.push(card);
        }
    });
    
    questionsToDeleteFromDb.forEach(card => {
        deleteQuestion(card);
    })
    deleteAllSurveyQuestionsDom()
}

init()