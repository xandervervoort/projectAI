import {SurveyToCreate} from "../Interfaces"
import {deleteAllSurveyQuestionsDom, initCreateAndEdit, postQuestions} from "./Exports/ExportCreateAndEdit";

const path = window.location.pathname
const segments = path.split('/').filter(seg => seg !== '')
const projectName = segments[1]
const backBTN = document.getElementById("BackButton") as HTMLButtonElement;
const postBTN = document.getElementById("PostButton") as HTMLButtonElement;

function init() {
    backBTN.addEventListener("click", () => {
        window.location.href = `/Project/Admin/${projectName}`;
    })
    postBTN.addEventListener("click", postSurvey)
    document.getElementById("ResetBtn").addEventListener("click", () => {
        deleteAllSurveyQuestionsDom()
    })
    initCreateAndEdit()
}

function handelIncorrectSuveyType(error: string) {
    alert(error)
    postBTN.disabled = false;
}

async function postSurvey() {
    postBTN.disabled = true;
    const surveyType = document.querySelector<HTMLInputElement>('input[name="survey-vorm"]:checked') as HTMLInputElement;
    const optIn = document.getElementById("survey-opt-in") as HTMLInputElement;

    if (surveyType?.value == null) {
        handelIncorrectSuveyType("please fill in the survey type")
        return
    }

    const survey: SurveyToCreate = {
        Type: surveyType.value,
        ProjectName: projectName,
        OptIn: optIn.checked,
    }
    
    const response = await fetch(`/api/Surveys`, {
        method: "POST",
        headers: {"Content-Type": "application/json"},
        body: JSON.stringify(survey)
    })

    if (response.status !== 201) {
        console.error("Failed to post the survey please try again later");
        return;
    }
    const data = await response.json();
    const allQuestions = Array.from(document.querySelectorAll<HTMLDivElement>("#add-questions .survey-question"));
    postQuestions(allQuestions, data.id)
}

init();