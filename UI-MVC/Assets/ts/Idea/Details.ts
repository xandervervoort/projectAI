import {Emoji} from "../Interfaces";

const path = window.location.pathname
const segments = path.split('/').filter(seg => seg !== '')
const ideaID = segments[2]
const projectName = segments[1]

const title = document.getElementById("Title")
const desctiptionParagraf = document.getElementById("Description")
const backButton = document.getElementById("BackButton") as HTMLButtonElement
const form = document.getElementById("CommentForm") as HTMLFormElement
const titleInput = document.getElementById("TitleInput") as HTMLTextAreaElement
const commentInput = document.getElementById("CommentInput") as HTMLTextAreaElement
const flaggedModal = document.getElementById("flaggedModal") as HTMLDialogElement
const titleAlert = document.getElementById("flaggedTitleAlert") as HTMLDivElement
const bodyAlert = document.getElementById("flaggedBodyAlert") as HTMLDivElement
const speakButton = document.getElementById("SpeakButton") as HTMLButtonElement

function backToIdeas() {
    window.location.href =
        `/Idea?projectName=${projectName}`
}

async function getIdea() {
    const response = await fetch(`/api/Ideas/${ideaID}/Idea`)
    if (!response.ok) {
        console.error("API error", response.status)
        return
    }

    const data = await response.json()
    title.innerText = data.title;
    desctiptionParagraf.innerText = data.body;

    const gallery = document.getElementById("IdeaGallery") as HTMLDivElement;

    if (gallery && data.images?.length) {
        gallery.classList.remove("hidden");
        data.images.forEach((img: { url: string; altText: string }) => {
            const el = document.createElement("img");
            el.src = img.url;
            el.alt = img.altText ?? "";
            gallery.appendChild(el);
        });
    }
    
    const emojiDiv = document.getElementById("Emoji_idea") as HTMLDivElement;
    if (!emojiDiv) return;
    
    data.emojis.forEach((emoji : Emoji)  => {
        const btn = emojiDiv.querySelector(`.ReactionButton[data-emoji="${emoji.name}"]`) as HTMLButtonElement;
        if (btn){
            const span = btn.querySelector(".count") as HTMLSpanElement;
            if (span) {
                span.innerText = emoji.count.toString();
            }
        }
    })
    
}

async function getReactions() {
    const response = await fetch(`/api/Ideas/${ideaID}/Reaction`)
    if (!response.ok) {
        console.error("API error", response.status)
        return
    }
    
    const reactions = await response.json()
    const commentList = document.getElementById("CommentList")!

    commentList.innerHTML = ""
    
    for (const reaction of reactions) {
        const comment = createReactionElement(reaction)
        commentList.appendChild(comment)
    }
}

function createReactionElement(reaction): HTMLDivElement {
    const div = document.createElement("div");
    div.className = "border border-base-300 rounded-md p-3 bg-base-200";

    if (reaction.title && reaction.title.trim() !== "") {
        const title = document.createElement("h3");
        title.className = "text-lg font-semibold text-base-content mb-1";
        title.innerText = reaction.title;
        div.appendChild(title);
    }

    const text = document.createElement("p");
    text.className = "text-base-content";
    text.textContent = reaction.body;
    div.appendChild(text);

    const emojiDiv = document.createElement("div");
    emojiDiv.className = "flex space-x-2 mt-4 ReactionBar";
    emojiDiv.dataset.type = "reaction";
    emojiDiv.dataset.id = reaction.id.toString();

    reaction.emojis.forEach((em) => {
        const btn = document.createElement("button");
        btn.className = "ReactionButton flex items-center space-x-1 px-2 py-1 bg-base-200 rounded hover:bg-base-300 text-sm";
        btn.dataset.emoji = em.name;

        const img = document.createElement("img");
        img.src = `/emoji/${em.name}.png`;
        img.alt = em.name;
        img.className = "w-5 h-5 transition-transform hover:scale-110";

        const span = document.createElement("span");
        span.className = "count";
        span.textContent = em.count.toString();

        btn.appendChild(img);
        btn.appendChild(span);
        emojiDiv.appendChild(btn);
    });

    div.appendChild(emojiDiv);

    return div;
}

async function postReaction(flagged: boolean = false) {
    const url = flagged
        ? `/api/Ideas/${ideaID}/Reaction/flagged`
        : `/api/Ideas/${ideaID}/Reaction`

    const response = await fetch(url, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({
            title: titleInput.value,
            body: commentInput.value,
        })
    })

    if (!response.ok) {
        console.error("error while creating reaction:", response.status)
        return
    }

    const data = await response.json()

    if (!data.flagged && !data.belowQuality) {
        titleInput.value = ""
        commentInput.value = ""
        await getReactions()
        return
    }

    // --- Quality score badge ---
    const scoreEl = document.getElementById("qualityScoreBadge")!
    if (scoreEl) {
        scoreEl.textContent = `Quality score: ${data.qualityScore}/100`
        scoreEl.className = data.qualityScore >= 60
            ? "badge badge-success"
            : data.qualityScore >= 35
                ? "badge badge-warning"
                : "badge badge-error"
    }

    // --- Quality threshold banner ---
    const qualityBanner = document.getElementById("qualityBanner")!
    if (data.belowQuality && !data.flagged) {
        qualityBanner.innerHTML = `
            <p class="font-semibold">Your reaction scored below the minimum quality threshold (35/100).</p>
            <p class="text-sm mt-1">Try to be more specific, constructive, and relevant. You can still post it as-is, or edit it first.</p>
        `
        qualityBanner.classList.remove("hidden")
    } else {
        qualityBanner.classList.add("hidden")
    }

    // --- Title reasons ---
    if (data.titleReasons?.length) {
        document.getElementById("flaggedTitleReasons")!.innerHTML =
            data.titleReasons.map((r: string) => `<p class="m-0">${r}</p>`).join("")
        titleAlert.classList.remove("hidden")
    } else {
        titleAlert.classList.add("hidden")
    }

    // --- Body reasons + tip ---
    if (data.bodyReasons?.length) {
        let bodyHtml = data.bodyReasons.map((r: string) => `<p class="m-0">${r}</p>`).join("")
        if (data.bodyTip) {
            bodyHtml += `<p class="text-sm mt-1 text-base-content/70">${data.bodyTip}</p>`
        }
        document.getElementById("flaggedBodyReasons")!.innerHTML = bodyHtml
        bodyAlert.classList.remove("hidden")
    } else if (data.bodyTip) {
        document.getElementById("flaggedBodyReasons")!.innerHTML =
            `<p class="text-xs text-base-content/70">${data.bodyTip}</p>`
        bodyAlert.classList.remove("hidden")
    } else {
        bodyAlert.classList.add("hidden")
    }

    flaggedModal.showModal()
}

document.getElementById("closeFlaggedModal").addEventListener("click", (e) => {
    e.stopPropagation()
    flaggedModal.close()
})
document.getElementById("btnSelfEdit").addEventListener("click", (e) => {
    e.stopPropagation()
    flaggedModal.close()
})

document.getElementById("btnPostFlagged").addEventListener("click",async  (e) => {
    e.stopPropagation()
    flaggedModal.close()
    await postReaction(true)
})


async function updateEmojiCounter(event) {
    const target = event.target as HTMLElement
    const button = target.closest(".ReactionButton") as HTMLButtonElement

    if (!button) return
    
    const emoji = button.dataset.emoji
    const bar = button.closest(".ReactionBar") as HTMLDivElement
    
    const type = bar.dataset.type
    var id;
    if (type === "idea"){
        id = ideaID;
    } else {
        id =  bar.dataset.id;
    }
    
    const response = await fetch(`/api/Ideas/${id}/${type}/emoji`, {
        method: "Put",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify({
            Name : emoji
        })
    })
    if (response.status != 200) {
        console.error("Failed to post emoji")
    }
    const newCount = await response.json()
    const countSpan = button.querySelector(".count") as HTMLElement

    countSpan.textContent = newCount.toString()  
}

async function speakIdea(e : Event) {
    e.stopPropagation()
    if(!speakButton) return
    speakButton.disabled = true;
    speakButton.textContent = "⏳ Loading…";

    try {
        const response = await fetch(`/api/Tts/idea/${ideaID}/speak`)
        if (!response.ok) {
            console.error("Failed to fetch audio", response.status)
            speakButton.textContent = "⚠ Error";
            return
        }

        const blob = await response.blob()
        const url = URL.createObjectURL(blob)
        const audio = new Audio(url)

        audio.onended = () => {
            URL.revokeObjectURL(url)
            speakButton.disabled = false;
            speakButton.textContent = "🔊 Read";
        }
        audio.onerror = () => {
            speakButton.disabled = false;
            speakButton.textContent = "⚠ Error";
        }

        speakButton.textContent = "🔊 Playing…";
        await audio.play()
    } catch (error) {
        console.log(error);
        speakButton.disabled = false;
        speakButton.textContent = "🔊 Read";
    }
}

if (speakButton) speakButton.addEventListener("click", speakIdea);

backButton.addEventListener("click", backToIdeas)
getIdea()
getReactions()

form.addEventListener("submit", async (e) => {
    e.preventDefault()
    await postReaction()
})
document.addEventListener("click", updateEmojiCounter)
