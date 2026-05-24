import { Idea } from "../Interfaces"

const span = document.getElementById("hiddenSpan") as HTMLSpanElement;
const projectName = span.dataset.project;
const container = document.getElementById("myIdeaCardContainer") as HTMLDivElement;
const backButton = document.getElementById("BackButton") as HTMLButtonElement;

async function LoadMyIdeas() : Promise<void> {
    container.innerHTML = `<p class="text-base-content/60">Loading ideas...</p>`;
    try {
        const response = await fetch(`/api/Ideas/${projectName}/GetMyIdeas`);
        if (response.status === 401) {
            container.innerHTML = `<p class="text-warning">You're not logged in as a participant. No session found.</p>`;
            return;
        }
        if (!response.ok) {
            container.innerHTML = `<p class="text-error">Something went wrong when loading your ideas.</p>`;
            return;
        }
        const ideas: Idea[] = await response.json();
        container.innerHTML = "";
        if (ideas.length === 0) {
            container.innerHTML = `
                <div class="text-center py-12">
                    <p class="text-base-content/60 mb-4">You haven't submitted any ideas for this project yet.</p>
                    <a href="/Idea/${projectName}/Create" class="btn btn-primary">+ New idea</a>
                </div>`;
            return;
        }
        for (const idea of ideas) {
            const card = document.createElement("div");
            card.className = "idea-card";
            const title = document.createElement("h3");
            title.className = "idea-card-title";
            title.textContent = idea.title;
            const body = document.createElement("p");
            body.className = "idea-card-body";
            body.textContent = idea.body;
            const footer = document.createElement("div");
            footer.className = "idea-card-footer";
            const topicBadge = document.createElement("span");
            topicBadge.className = "badge badge-primary";
            topicBadge.textContent = idea.topic;
            const postedAt = document.createElement("span");
            postedAt.className = "idea-date";
            const date = new Date(idea.postedAt);
            postedAt.textContent = `Gepost op ${date.toLocaleDateString("nl-BE", {
                day: "numeric",
                month: "short",
                year: "numeric"
            })}`;
            if (idea.images?.length) {
                const thumb = document.createElement("img");
                thumb.src = idea.images[0].url;
                thumb.alt = idea.images[0].altText ?? "";
                thumb.className = "idea-card-thumb";
                card.appendChild(thumb);
            }
            if (idea.aiFlagged) {
                const flagBadge = document.createElement("span");
                flagBadge.className = "badge badge-warning ml-2";
                flagBadge.textContent = "In review";
                footer.appendChild(flagBadge);
            }
            footer.prepend(topicBadge);
            footer.appendChild(postedAt);
            card.appendChild(title);
            card.appendChild(body);
            card.appendChild(footer);

            card.addEventListener("click", () => {
                window.location.href = `/Idea/${projectName}/${idea.id}`;
            })

            container.appendChild(card);
        }
    } catch (error) {
        container.innerHTML = `<p class="text-error">Something went wrong when loading your ideas.</p>`;
        console.error(error);
    }
}


function init(){
    backButton.addEventListener("click", () => {
        window.location.href = `/Idea?projectName=${projectName}`;
    });
    
    LoadMyIdeas();
}

document.addEventListener("DOMContentLoaded", init);