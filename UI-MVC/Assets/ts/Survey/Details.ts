import {Answer, ProjectSurvey, Question, QuestionOption, SurveyQuestion} from "../Interfaces";

const path = window.location.pathname
const segments = path.split('/').filter(seg => seg !== '')
const projectName = segments[1]
const answersDiv = document.getElementById("Answers") as HTMLDivElement
const backBTN = document.getElementById("back-btn") as HTMLButtonElement

function init() {
    backBTN.addEventListener("click", back)
    fetchAnswers()
}

function back(){
    window.location.replace(`/Project/Admin/${projectName}`)
}

async function fetchAnswers() {
    const response = await fetch(`/api/Surveys/${projectName}`, {
        method: "GET",
        headers: {"Content-Type": "application/json"},
    })

    if (response.ok) {
        const data = await response.json()

        const project: ProjectSurvey = data
        const surveys: SurveyQuestion[] = project.survey
        let questions: Question[] = []

        surveys.forEach(survey => {
            survey.questions.forEach(question => {
                questions.push(question)
            })
        })

        renderQuestions(questions)
    }
}

function renderQuestions(questions: Question[]) {
    questions.forEach(question => {
        switch (question.type) {
            case 0: //Radio
            case 1: //checkbox
                renderSetValues(question, false)
                break
            case 2: //range
                renderSetValues(question, true)
                break
            case 3: //open
                renderOpenQuestion(question)
                break
            default:
                console.error(`${question.type} is not a valid type of question`)
                break
        }
    })
}

function renderSetValues(question: Question, range: boolean) {
    const questionDiv = document.createElement("div") as HTMLDivElement
    questionDiv.className = "survey-question"

    const questionTitle = document.createElement("label") as HTMLLabelElement
    questionTitle.innerText = question.questionTitle
    questionDiv.appendChild(questionTitle)

    const totalAmountAnwsers = question.answers.length

    if (range) {
        const minLabel = document.createElement("p") as HTMLParagraphElement
        minLabel.innerText = question.options[1].value
        questionDiv.appendChild(minLabel)

        for (let i = 0; i <= 10; i++) {
            const count = question.answers.filter(
                answer => Number(answer.value) === i
            ).length

            const percentage = totalAmountAnwsers > 0
                ? (count / totalAmountAnwsers) * 100
                : 0

            const optionDiv = document.createElement("div") as HTMLDivElement
            optionDiv.className = "mb-3"

            const topRow = document.createElement("div") as HTMLDivElement
            topRow.className = "flex justify-between mb-1"

            const optionValue = document.createElement("p") as HTMLParagraphElement
            optionValue.innerText = i.toString()

            const countValue = document.createElement("p") as HTMLParagraphElement
            countValue.innerText = percentage.toFixed(2) + "%"

            topRow.appendChild(optionValue)
            topRow.appendChild(countValue)

            const progress = document.createElement("progress") as HTMLProgressElement
            progress.className = "progress progress-primary w-full"
            progress.max = 100
            progress.value = percentage

            optionDiv.appendChild(topRow)
            optionDiv.appendChild(progress)
            questionDiv.appendChild(optionDiv)
        }

        const maxLabel = document.createElement("p") as HTMLParagraphElement
        maxLabel.innerText = question.options[0].value
        questionDiv.appendChild(maxLabel)

    } else {
        question.options.forEach((option: QuestionOption) => {
            const count = question.answers.filter(
                answer => answer.value === option.value
            ).length

            const percentage = totalAmountAnwsers > 0
                ? (count / totalAmountAnwsers) * 100
                : 0

            const optionDiv = document.createElement("div") as HTMLDivElement
            optionDiv.className = "mb-3"

            const topRow = document.createElement("div") as HTMLDivElement
            topRow.className = "flex justify-between mb-1"

            const optionValue = document.createElement("p") as HTMLParagraphElement
            optionValue.innerText = option.value

            const countValue = document.createElement("p") as HTMLParagraphElement
            countValue.innerText = percentage.toFixed(2) + "%"

            topRow.appendChild(optionValue)
            topRow.appendChild(countValue)

            const progress = document.createElement("progress") as HTMLProgressElement
            progress.className = "progress progress-primary w-full"
            progress.max = 100
            progress.value = percentage

            optionDiv.appendChild(topRow)
            optionDiv.appendChild(progress)
            questionDiv.appendChild(optionDiv)
        })
    }

    answersDiv.appendChild(questionDiv)
}

function renderOpenQuestion(question: Question) {
    const questionDiv = document.createElement("div") as HTMLDivElement
    questionDiv.className = "survey-question"

    const questionTitle = document.createElement("label") as HTMLLabelElement
    questionTitle.innerText = question.questionTitle
    questionDiv.appendChild(questionTitle)
    
    const carouselDiv = document.createElement("div") as HTMLDivElement
    carouselDiv.className = "answer-carousel"

    let currentIndex = 0
    
    const answerText = document.createElement("p") as HTMLParagraphElement
    answerText.innerText = question.answers[currentIndex]?.value || ""

    const prevButton = document.createElement("button") as HTMLButtonElement
    prevButton.innerText = "←"

    prevButton.addEventListener("click", () => {
        currentIndex =
            (currentIndex - 1 + question.answers.length) %
            question.answers.length

        answerText.innerText = question.answers[currentIndex].value
    })
    
    const nextButton = document.createElement("button") as HTMLButtonElement
    nextButton.innerText = "→"

    nextButton.addEventListener("click", () => {
        currentIndex =
            (currentIndex + 1) % question.answers.length

        answerText.innerText = question.answers[currentIndex].value
    })

    carouselDiv.appendChild(prevButton)
    carouselDiv.appendChild(answerText)
    carouselDiv.appendChild(nextButton)

    questionDiv.appendChild(carouselDiv)
    answersDiv.appendChild(questionDiv)
}

init()