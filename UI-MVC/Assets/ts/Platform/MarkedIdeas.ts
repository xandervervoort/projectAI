import {FlaggedIdea} from "../Interfaces";

const flaggedList = document.getElementById("FlaggedList");
const emptyState = document.getElementById("EmptyState");
const loadingState = document.getElementById("LoadingState");
const flaggedCount = document.getElementById("FlaggedCount");

function init(){
    load()
}

async function fetchFlaggedIdeas(): Promise<FlaggedIdea[]> {
    const response = await fetch("/api/Platforms/flagged-ideas");
    if (!response.ok) throw new Error("failed to fetch: " + response.statusText);
    return response.json();
}

async function approveIdea(id: number): Promise<void> {
    const response = await fetch("/api/Platforms/ideas/" + id + "/approve", {method: "PUT"});
    if (!response.ok) throw new Error("failed to approve: " + response.statusText);
}

async function deleteIdea(id: number): Promise<void> {
    const response = await fetch("/api/Platforms/ideas/" + id + "/delete", {method: "DELETE"});
    if (!response.ok) throw new Error("failed to delete: " + response.statusText);
}

function formatDate(dateStr: string): string {
    return new Date(dateStr).toLocaleDateString("nl-BE", {
        day: "2-digit", month: "2-digit", year: "numeric",
        hour: "2-digit", minute: "2-digit",
    });
}

function removeCard(card: HTMLElement): void {
    card.style.transition = "opacity 0.2s, transform 0.2s";
    card.style.opacity = "0";
    card.style.transform = "translateX(12px)";
    setTimeout((): void => {
        card.remove();
        updateCount();
        if (flaggedList.children.length === 0) showEmpty()
    }, 200)
}

function updateCount(): void {
    const remaining: number = flaggedList.children.length;
    flaggedCount.textContent = remaining.toString();
}

function showEmpty(): void {
    emptyState.classList.remove("hidden");
    emptyState.classList.add("flex");
}

function buildCard(idea: FlaggedIdea): HTMLElement {
    const card = document.createElement("div");
    card.className = [
        "bg-base-100 border border-warning/40 rounded-xl p-5",
        "flex flex-col gap-3 shadow-sm"
    ].join(" ");
    card.dataset.id = idea.id.toString();

    card.innerHTML = `
        <div class="flex items-start justify-between gap-4">
            <div class="flex flex-col gap-1 flex-1 min-w-0">
                <div class="flex items-center gap-2 flex-wrap">
                    <span class="badge badge-warning badge-sm gap-1">
                        <svg xmlns="http://www.w3.org/2000/svg" class="w-3 h-3" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
                    <path stroke-linecap="round" stroke-linejoin="round" d="M12 9v2m0 4h.01M10.29 3.86L1.82 18a2 2 0 001.71 3h16.94a2 2 0 001.71-3L13.71 3.86a2 2 0 00-3.42 0z"/>
                    </svg>
                    AI Flagged
                    </span>
                    <span class="badge badge-ghost badge-sm">${idea.topicDescription}</span>
                    ${idea.qualityScoreAi > 0 ? scoreAiBadge(idea.qualityScoreAi) : ""}
                    <span class="text-xs text-base-content/40">${formatDate(idea.postedAt)}</span>
                </div>
                <h2 class="font-semibold text-base-content text-base leading-snug">${idea.title}</h2>
            </div>
        </div>

        <p class="text-sm text-base-content/70 leading-relaxed">${idea.body}</p>
        
        <div class="flex items-center gap-2 pt-1 border-t border-base-200">
            <button class="btn btn-sm btn-success gap-1.5 approve-btn">
                <svg xmlns="http://www.w3.org/2000/svg" class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
                    <path stroke-linecap="round" stroke-linejoin="round" d="M5 13l4 4L19 7"/>
                </svg>
                Approve
            </button>
            <button class="btn btn-sm btn-error btn-outline gap-1.5 delete-btn">
                <svg xmlns="http://www.w3.org/2000/svg" class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
                    <path stroke-linecap="round" stroke-linejoin="round" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16"/>
                </svg>
                Delete
            </button>
            <span class="action-status ml-auto text-xs text-base-content/40"></span>
        </div>
    `;

    const approveBtn    = card.querySelector(".approve-btn") as HTMLButtonElement;
    const deleteBtn     = card.querySelector(".delete-btn")  as HTMLButtonElement;
    const status        = card.querySelector(".action-status") as HTMLSpanElement;
    
    approveBtn.addEventListener("click",async () => {
        approveBtn.disabled = true;
        deleteBtn.disabled  = true;
        status.textContent = formatDate("Approving..");
        try {
            await approveIdea(idea.id);
            removeCard(card);
        } catch {
            status.textContent = "failed try again."
            approveBtn.disabled = false;
            deleteBtn.disabled  = false;
        }
    });

    deleteBtn.addEventListener("click",async () => {
        approveBtn.disabled = true;
        deleteBtn.disabled  = true;
        status.textContent = formatDate("Deleting..");
        try {
            await deleteIdea(idea.id);
            removeCard(card);
        } catch {
            status.textContent = "failed try again."
            approveBtn.disabled = false;
            deleteBtn.disabled  = false;
        }
    })

    return card;
}

async function load() : Promise<void> {
    try {
        const ideas : FlaggedIdea[] = await fetchFlaggedIdeas();
        
        loadingState.remove()
        
        if (ideas.length === 0) {
            showEmpty();
            flaggedCount.textContent = "0";
            return 
        }
        
        flaggedCount.textContent = ideas.length.toString();
        for (const idea of ideas) {
            flaggedList.append(buildCard(idea));
        }
    } catch (e) {
        loadingState.remove();
        flaggedList.innerHTML = `
        <div class="alert-error alert">
            <span>Could not load flagged ideas. Please refresh</span>
        </div>
        `;
        console.error(e);
    }
}

function scoreAiBadge(score: number): string {
    const cls = score >= 60 ? "badge-success"
        : score >= 35 ? "badge-warning"
            : "badge-error";
    return `<span class="badge ${cls} badge-sm">Quality: ${score}/100</span>`;
}
init()