import {ProjectSurvey} from "../Interfaces";

const path = window.location.pathname
const segments = path.split('/').filter(seg => seg !== '')
const projectName = segments[2]
const welcomeText = document.getElementById("Welcome") as HTMLElement
const surveyBTN = document.getElementById("survey") as HTMLButtonElement

function init(){
    if (welcomeText) {
        welcomeText.innerHTML = `${projectName} Dashbord`
    }
    surveyCreateView()
}

async function surveyCreateView() {
    const response =  await fetch(`/api/Projects/${projectName}/survey`, {
        headers: { "accept": "application/json" },
    })

    if (!response.ok) {
        surveyBTN.innerText = "Error loading survey"
        return
    }
    
    const data :ProjectSurvey = await response.json()

    if (data.survey[0] && (data.state == "Active" || data.state == "Archived")) {
        surveyBTN.innerText = "Anwsers"
        surveyBTN.addEventListener("click", () => {
            window.location.href = `/Survey/${projectName}/Answers`
        })
    } else if (data.survey[0] && data.state == "Draft") {
        surveyBTN.innerText = "Edit Survey"
        surveyBTN.addEventListener("click", () => {
            window.location.href = `/Survey/${projectName}/Edit`
        })
    } else {
        surveyBTN.innerText = "Create Survey"
        surveyBTN.addEventListener("click", () => {
            window.location.href = `/Survey/${projectName}/Create`
        })
    }
}

init()