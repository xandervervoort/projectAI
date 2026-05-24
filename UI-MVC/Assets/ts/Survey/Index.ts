import {SurveyQuestion} from "../Interfaces";
import {handelScroll} from "./TypeOfSurvey/Scroll";
import {handelChat} from "./TypeOfSurvey/Chat";

const path = window.location.pathname;
const segments = path.split("/").filter(seg => seg !== "");
const projectName = segments[1];


function init(){
    loadSurvey();
    document.getElementById("back-btn").addEventListener("click", back);
}

function back(){
    window.location.replace(`/Project/${projectName}`);
}

async function loadSurvey(): Promise<void> {
    const projectResponse = await fetch(`/api/Surveys/${projectName}`)
    
    if(!projectResponse.ok){
        console.error("Failed to load project surveys")
        return
    }
    
    const projectData = await projectResponse.json();
    const surveyId : number = projectData?.survey?.[0]?.id;
    
    if(!surveyId){
        console.error("No survey found for this project")
        return
    }
    
    const response = await fetch(`/api/Surveys/${projectName}/${surveyId}`)

    if (!response.ok) {
        console.error("Failed to load survey")
        return
    }
    const survey: SurveyQuestion = await response.json()
    
    if (survey.type === "Scroll"){
        handelScroll(survey.questions)
    } else if (survey.type == "Chat"){
        handelChat(survey.questions, surveyId)
    }
}

init()