import {Idea, Topic} from "../Interfaces";

const dropdown = document.getElementById('IdeaTopicDropdown') as HTMLSelectElement;
const newIdeaButton = document.getElementById('NewIdeaButton') as HTMLButtonElement;
const myIdeaButton = document.getElementById('MyIdeaButton') as HTMLButtonElement;
const page = document.getElementById('ideaPage') as HTMLElement;
const projectName = page.dataset.project;
const ideaCardContainer = document.getElementById("ideaCardContainer") as HTMLDivElement;
const sortButtons = document.querySelectorAll<HTMLButtonElement>('.sort-btn')
let currentSort: 'random' | 'similar' | 'controversial' = 'random';

function showToast(message: string): void {
    const toast = document.createElement('div');
    toast.className = 'idea-toast';
    toast.textContent = message;
    document.body.appendChild(toast);
    requestAnimationFrame(() => toast.classList.add('idea-toast--visible'));
    setTimeout(() => {
        toast.classList.remove('idea-toast--visible');
        toast.addEventListener('transitionend', () => toast.remove(), { once: true });
    }, 3500);
}

sortButtons.forEach(btn => {
    btn.addEventListener('click', () => {
        sortButtons.forEach(b => b.classList.remove('active'));
        btn.classList.add('active');
        currentSort = btn.dataset.sort as typeof currentSort;
        loadIdeas(dropdown.value);
    });
});

async function loadTopics(): Promise<void> {
    try {
        const response: Response = await fetch(`/api/Ideas/${projectName}/topics`, {
            headers: { "Accept": "application/json" }
        });

        const topics: Topic[] = await response.json();

        dropdown.innerHTML = '';

        const placeholder: HTMLOptionElement = document.createElement('option');
        placeholder.value = '';
        placeholder.text = 'Select a topic';
        dropdown.appendChild(placeholder);

        for (const topic of topics) {
            const option: HTMLOptionElement = document.createElement('option');
            option.value = topic.value;
            option.text = topic.value;
            dropdown.appendChild(option);
        }

    } catch (err) {
        alert("Something went wrong while loading topics.");
        console.error(err);
    }
}

function setupButtons(): void {
    newIdeaButton.addEventListener('click', () => {
        window.location.href = `/Idea/${projectName}/Create`;
    });

    myIdeaButton.addEventListener('click', () => {
        window.location.href = `/Idea/MyIdeas?projectName=${projectName}`;
    });
}

function getEndpoint(): string {
    switch (currentSort) {
        case 'similar':       return `/api/Ideas/${projectName}/GetSortedIdeas`;
        case 'controversial': return `/api/Ideas/${projectName}/GetControversialIdeas`;
        default:              return `/api/Ideas/${projectName}/GetAllIdeas`;
    }
}

function shuffle<T>(arr: T[]): T[] {
    const a = [...arr];
    for (let i = a.length - 1; i > 0; i--) {
        const j = Math.floor(Math.random() * (i + 1));
        [a[i], a[j]] = [a[j], a[i]];
    }
    return a;
}

function buildCard(idea: Idea, highlight = false): HTMLDivElement {
    const card = document.createElement("div");
    card.className = highlight ? "idea-card idea-card--new" : "idea-card";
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
    postedAt.textContent = `Posted ${date.toLocaleDateString("en-GB", {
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
    if (highlight) {
        const yourBadge = document.createElement("span");
        yourBadge.className = "badge badge-success badge-sm";
        yourBadge.textContent = "✓ Your idea";
        footer.appendChild(yourBadge);
    }
    footer.appendChild(topicBadge);
    footer.appendChild(postedAt);
    card.appendChild(title);
    card.appendChild(body);
    card.appendChild(footer);
    card.addEventListener("click", () => {
        window.location.href = `/Idea/${projectName}/${idea.id}`;
    });
    return card;
}

function renderSortLabel(sort: typeof currentSort): string {
    if (sort === 'similar')       return 'Sorted by similarity to your last idea';
    if (sort === 'controversial') return 'Sorted by most different from your last idea';
    return '';
}

async function loadIdeas(topic: string = ""): Promise<void> {
    try {
        ideaCardContainer.innerHTML = `<div class="sort-loading">Loading ideas…</div>`;

        const [allRes, myRes] = await Promise.all([
            fetch(getEndpoint()),
            fetch(`/api/Ideas/${projectName}/GetMyIdeas`)
        ]);


        if (!allRes.ok) {
            ideaCardContainer.innerHTML = `<p class="sort-error">Something went wrong while loading ideas.</p>`;
            return;
        }

        let ideas: Idea[] = await allRes.json();
        const myIdeas: Idea[] = myRes.ok ? await myRes.json() : [];
        const myIdeaIds = new Set(myIdeas.map(i => i.id));
        const newIdeaTitle = sessionStorage.getItem('newIdeaTitle');

        if (currentSort === 'random') {
            ideas = shuffle(ideas);
        }

        const filteredIdeas = topic === ""
            ? ideas
            : ideas.filter(idea => idea.topic === topic);

        ideaCardContainer.innerHTML = "";

        const label = renderSortLabel(currentSort);
        if (label) {
            const hint = document.createElement("p");
            hint.className = "sort-hint";
            hint.textContent = label;
            ideaCardContainer.appendChild(hint);
        }

        const justPosted = newIdeaTitle !== null && myIdeas.length > 0
            ? (myIdeas.find(i => i.title === newIdeaTitle) ?? myIdeas[0])
            : null;

        if (justPosted) {
            const pinnedCard = buildCard(justPosted, true);
            pinnedCard.classList.add('idea-card--just-posted');

            ideaCardContainer.appendChild(pinnedCard);
        }
        for (const idea of filteredIdeas) {
            if (idea.aiFlagged) continue;
            if (justPosted && idea.id === justPosted.id) continue;
            ideaCardContainer.appendChild(buildCard(idea, myIdeaIds.has(idea.id)));
        }
    } catch (err) {
        ideaCardContainer.innerHTML = `<p class="sort-error">Something went wrong while loading ideas.</p>`;
        console.error(err);
    }
}

dropdown.addEventListener('change', () => {
    loadIdeas(dropdown.value);
});

loadTopics();
setupButtons();

const pendingToast = sessionStorage.getItem('newIdeaTitle');
if (pendingToast !== null) {
    showToast('🎉 Your idea was added!');
}
loadIdeas("").then(() => {
    sessionStorage.removeItem('newIdeaTitle');
});