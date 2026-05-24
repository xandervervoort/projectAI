import {Project, UpdateProjectState} from "../Interfaces";

const summaryButton = document.getElementById('SummaryButton') as HTMLButtonElement;
const newProjectButton = document.getElementById('NewProjectButton') as HTMLButtonElement;
const page = document.getElementById('PlatformPage') as HTMLElement;
const companyName = page.dataset.company;
const totalProjectCount = document.getElementById("TotalProjectCount") as HTMLLabelElement;
const activeProjectCount = document.getElementById("ActiveProjectCount") as HTMLLabelElement;
const draftProjectCount = document.getElementById("DraftProjectCount") as HTMLLabelElement;
const archivedProjectCount = document.getElementById("ArchivedProjectCount") as HTMLLabelElement;
const projectFillDiv = document.getElementById('ProjectFill') as HTMLDivElement;
const popUp = document.getElementById('popUp') as HTMLDialogElement;
const popUpText = document.getElementById('allowed') as HTMLParagraphElement;
let currentState = ""

function init(): void {
    newProjectButton.addEventListener('click', () => {
        window.location.href = `/Project/Create`
    })

    setupFilters();
    loadProjects();

    document.querySelectorAll(".close").forEach((element) => {
        element.addEventListener("click", (e) => closePopUp(e));
    })
}

async function loadProjects(): Promise<void> {
    const response = await fetch(`/api/Platforms/projects`)
    if (!response.ok) {
        console.error("Failed to fetch projects:", response.status, response.statusText);
        return;
    }
    const projects: Project[] = await response.json()

    totalProjectCount.textContent = projects.length.toString();
    activeProjectCount.textContent = projects.filter(p => p.state === "Active").length.toString();
    draftProjectCount.textContent = projects.filter(p => p.state === "Draft").length.toString();
    archivedProjectCount.textContent = projects.filter(p => p.state === "Archived").length.toString();

    projectFillDiv.innerHTML = ""
    const filtered = (currentState === "" || currentState.toLowerCase() === "all")
        ? projects
        : projects.filter(p => p.state.toLowerCase() === currentState.toLowerCase())

    for (const project of filtered) {

        const card = document.createElement("div")
        card.classList.add("project-card")

        card.innerHTML = `
            <div class="card-top">
                <h2>${project.name}</h2>
            </div>

            <div class="card-meta">
                <span>📄 ${project.ideasCount} ideeën</span>
                <span>${project.participants} deelnemers</span>
            </div>

            <hr />

            <div class="card-dates">
            <div>
            <p>Aangemaakt: ${formatDate(project.createdAt)}</p>
            <p>Laatst gewijzigd: ${formatDate(project.lastChanged)}</p>
                </div>

                <select class="state-dropdown">
                    <option ${project.state === "Active" ? "selected" : ""} ${project.state === "Archived" || project.state === "Active" ? "disabled" : ""}>Draft</option>
                    <option ${project.state === "Active" ? "selected" : ""} ${project.state === "Archived" ? "disabled" : ""}>Active</option>
                    <option ${project.state === "Archived" ? "selected" : ""}>Archived</option>
                </select>
            </div>

            <div class="card-actions">
                <button class="open-btn">Open Project</button>
                <div class="icons">
                    <span>📋</span>
                    <span>📁</span>
                    <span>🗑️</span>
                </div>
            </div>

            <div class="card-link">
                <strong>Unieke Link:</strong> project-${project.id}
            </div>
        `

        card.querySelector(".state-dropdown").addEventListener("change", () => {
            stateHandler(card, project)
        })

        card.querySelector(".open-btn")?.addEventListener("click", (e) => {
            e.stopPropagation()
            window.location.href = `/Project/Admin/${project.name}`
        })

        projectFillDiv.appendChild(card)
    }
}

function filterProjects(state: string) {
    currentState = state
    loadProjects()
}

function setupFilters(): void {
    document.querySelectorAll(".tab").forEach(tab => {
        tab.addEventListener("click", () => {
            document.querySelectorAll(".tab").forEach(t => t.classList.remove("tab-active"))
            tab.classList.add("tab-active")

            const state = (tab as HTMLElement).dataset.filter || ""
            filterProjects(state)
        })
    })
}

function formatDate(dateStr: string): string {
    return new Date(dateStr).toLocaleDateString("nl-BE")
}

function stateHandler(card: HTMLDivElement, project: Project) {
    const pState = project.state
    const dropdown = card.querySelector(".state-dropdown") as HTMLSelectElement
    const dropValue = dropdown.value

    if ((pState === "Archived" && (dropValue === "Draft" || dropValue === "Active")) ||
        (pState === "Active" && dropValue === "Draft")) {
        dropdown.value = pState
        showPopUp(`You are not allowed to put your project back into ${dropValue} state if your project is already in the ${pState} state.`)
        return
    }

    const updateProject: UpdateProjectState = {
        Id: project.id,
        State: dropValue,
    }
    updateProectState(updateProject)
}

async function updateProectState(updateProject: UpdateProjectState) {
    const response = await fetch(`/api/Projects`, {
        method: "PUT",
        headers: {"Content-Type": "application/json"},
        body: JSON.stringify(updateProject),
    })

    if (!response.ok) {
        const errorText = await response.text();
        console.error(errorText);
        alert("Update failed");
        return;
    }

    loadProjects()
    alert("Updated successfully.");
}

function showPopUp(text: string) {
    popUpText.innerText = text;
    popUp.showModal()
}

function closePopUp(event: Event) {
    event.stopPropagation()
    popUp.close()
}

init()