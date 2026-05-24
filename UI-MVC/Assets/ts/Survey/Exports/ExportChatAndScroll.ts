import {Answer, NewContact} from "../../Interfaces";

const path = window.location.pathname
const segments = path.split('/').filter(seg => seg !== '')
const projectName = segments[1]
const popUp = document.getElementById("popUp") as HTMLDialogElement
const emailInput = document.getElementById("emailInput") as HTMLInputElement;
let anw: Answer[] = [];
export async function postAnswers(answers: Answer[]) {
    const response = await fetch(`/api/Surveys/submit`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ answers: answers })
    })

    if (response.ok) {
        document.cookie = "survey_completed=true; path=/; max-age=2592000"
        alert("Survey sent!")
        window.location.href = `/Idea?projectName=${projectName}`
    } else {
        alert("Something went wrong")
    }
    return;
}

export function handelOptIn(answers: Answer[]) {
    anw = answers
    document.getElementById("closePopUp").addEventListener("click", (e) => {closePopUp(e)})
    document.getElementById("close").addEventListener("click", (e) => {closePopUp(e)})
    emailInput.addEventListener("input", () => checkInput(document.getElementById("accept") as HTMLButtonElement))
    document.getElementById("accept").addEventListener("click", (e) => {postEmail(e)})
    openPopUP()
}

function openPopUP(){
    popUp.showModal()
}

function closePopUp(event: Event) {
    event.stopPropagation()
    popUp.close()
    postAnswers(anw)
}

function checkInput(btn: HTMLButtonElement) {
    const value = emailInput.value.trim();

    const isValidEmail =
        emailInput.validity.valid &&
        /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(value);

    btn.disabled = !isValidEmail;
}

async function postEmail(event : Event) {
    const email = emailInput.value.trim();

    const isValidEmail = /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email);

    if (!isValidEmail) {
        console.warn("Invalid email");
        return;
    }
    
    const contact : NewContact = {
        Email: emailInput.value.trim(),
    }

    const response = await fetch(`/api/ContactsInfo`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(contact)
    })

    if (response.status === 201) {
        console.log("noted contact")
    } else {
        console.error("error occured on posting contact")
        return
    }
    closePopUp(event)
}