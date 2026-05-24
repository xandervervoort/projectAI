import {ModelResult, NewIdea, AiSuggestion} from "../Interfaces";

// --DOM ----
const titleInput            = document.getElementById("TitelInput")             as HTMLInputElement
const bodyInput             = document.getElementById("DescriptionInput")      as HTMLInputElement
const topicSelect = document.getElementById("TopicSelect") as HTMLSelectElement

const imagesInput  = document.getElementById("ImagesInput")  as HTMLInputElement;
const imagesBox    = document.getElementById("imagesBox")     as HTMLDivElement;
const imagePreview = document.getElementById("imagePreview")  as HTMLDivElement;
let selectedImages: File[] = [];

const backButton            = document.getElementById("BackButton")             as HTMLButtonElement
const postButton            = document.getElementById("PostButton")             as HTMLButtonElement
const page                  = document.getElementById("ideaPage")               as HTMLElement

const path = window.location.pathname
const segments = path.split('/').filter(seg => seg !== '')
const projectName = segments[1]

// --Modals ----
const flaggedModal          = document.getElementById("flaggedModal")           as HTMLDialogElement
const titleAlert            = document.getElementById("flaggedTitleAlert")      as HTMLDivElement
const bodyAlert             = document.getElementById("flaggedBodyAlert")       as HTMLDivElement
const btnSelfEdit           = document.getElementById("btnSelfEdit")            as HTMLButtonElement
const btnAIOptimize         = document.getElementById("btnAiOptimize")          as HTMLButtonElement
const btnFlaggedClose       = document.getElementById("closeFlaggedModal")      as HTMLButtonElement

const SuggestionModal       = document.getElementById("SuggestionModal")        as HTMLDialogElement
const LoadingSpinner        = document.getElementById("LoadingSpinner")         as HTMLDivElement
const SuggestionTitleWrap   = document.getElementById("SuggestionTitleWrap")    as HTMLDivElement
const SuggestionBodyWrap    = document.getElementById("SuggestionBodyWrap")     as HTMLDivElement
const SuggestionTitleText   = document.getElementById("aiSuggestionTitle")  as HTMLParagraphElement
const SuggestionBodyText    = document.getElementById("aiSuggestionBody")   as HTMLParagraphElement
const btnAcceptAi           = document.getElementById("btnAcceptAi")            as HTMLButtonElement
const btnPostFlagged        = document.getElementById("btnPostFlagged")         as HTMLButtonElement
const btnSuggestionClose    = document.getElementById("closeSuggestionModal")   as HTMLButtonElement

const modalStuck            = document.getElementById("StuckModal")             as HTMLDialogElement
const btnStuckClose         = document.getElementById("closeStuckModal")        as HTMLButtonElement    

// --State
let currentResult : ModelResult | null = null

function init(){
    backButton.addEventListener("click", backToIdeas)
    postButton.addEventListener("click", postIdea)

    btnFlaggedClose.addEventListener("click", function () {flaggedModal.close()})
    btnSelfEdit.addEventListener("click", function () {flaggedModal.close()})
    btnAIOptimize.addEventListener("click",async () => {
        flaggedModal.close()
        if(!currentResult?.original) {
            modalStuck.showModal()
            return
        }
        openSuggestionModal()
        fetchAiSuggestion()
    })

    btnSuggestionClose.addEventListener("click", function () {SuggestionModal.close()})
    btnAcceptAi.addEventListener("click", function () {
        if (currentResult?.flaggedFields.includes('title') && SuggestionTitleText.textContent)
            titleInput.value = SuggestionTitleText.textContent
        if (currentResult?.flaggedFields.includes('body') && SuggestionBodyText.textContent)
            bodyInput.value = SuggestionBodyText.textContent
        clearHighlights()
        SuggestionModal.close()
    })

    btnPostFlagged.addEventListener("click", createFlagged)
    btnStuckClose.addEventListener("click", () => modalStuck.close())
}

// --Navigation ----
function backToIdeas(): void {
    window.location.href = `/Idea?projectName=${projectName}`
}

// --Validate ----
function validate(idea: NewIdea): boolean {
    if(!idea.title || !idea.body) {
        alert("Fill the title and description in.")
        return false
    }
    if(!idea.Topic) {
        alert("Selecteer een topic")
        return false
    }
    if(idea.body.trim().split(/\s+/).length < 50) {
        alert("Description must contain at least 50 words.")
        return false
    }
    return true
}

// -- Field Highlighting ----
function highlightFlaggedFields(fields: ('title' | 'body')[]): void {
   clearHighlights()
    fields.forEach((field) => {
        if (field === "title") titleInput.classList.add("input-error")
        if (field === "body") bodyInput.classList.add("textarea-error")
    })
}

function clearHighlights(): void {
    titleInput.classList.remove("input-error")
    bodyInput.classList.remove("textarea-error")
}

// --Modals ----
function openFlaggedModal(result: ModelResult): void {
    const scoreEl = document.getElementById("qualityScoreBadge")!
    scoreEl.textContent = `Quality score: ${result.qualityScore}/100`
    scoreEl.className = result.qualityScore >= 60
        ? "badge badge-success"
        : result.qualityScore >= 35
            ? "badge badge-warning"
            : "badge badge-error"
    
    if (result.flaggedFields.includes('title') && result.titleReasons.length) {
        document.getElementById("flaggedTitleReasons")!.innerHTML = 
            result.titleReasons.map(r => `<p class="text-xs m-0">${r}</p>`).join("");
        if (result.titleTip) {
            document.getElementById("flaggedTitleReasons")!.innerHTML +=
                `<p class="text-xs mt-1 text-base-content/70">💡 ${result.titleTip}</p>`
        }
        titleAlert.classList.remove("hidden")
    } else {
        if (result.titleTip) {
            document.getElementById("flaggedTitleReasons")!.innerHTML =
                `<p class="text-xs text-base-content/70">💡 ${result.titleTip}</p>`
            titleAlert.classList.remove("hidden")
        } else {
            titleAlert.classList.add("hidden")
        }
    }

    if (result.flaggedFields.includes('body') && result.bodyReasons.length) {
        document.getElementById("flaggedBodyReasons")!.innerHTML =
            result.bodyReasons.map(r => `<p class="text-xs m-0">${r}</p>`).join("");
        if (result.bodyTip) {
            document.getElementById("flaggedBodyReasons")!.innerHTML +=
                `<p class="text-xs mt-1 text-base-content/70">💡 ${result.bodyTip}</p>`
        }
        bodyAlert.classList.remove("hidden")
    } else {
        if (result.bodyTip) {
            document.getElementById("flaggedBodyReasons")!.innerHTML =
                `<p class="text-xs text-base-content/70">💡 ${result.bodyTip}</p>`
            bodyAlert.classList.remove("hidden")
        } else {
            bodyAlert.classList.add("hidden")
            bodyAlert.classList.add("hidden")
        }
    }
    
    flaggedModal.showModal()
}

function openSuggestionModal(): void {
    
    SuggestionTitleWrap.classList.add("hidden")
    SuggestionBodyWrap.classList.add("hidden")
    LoadingSpinner.classList.remove("hidden")
    btnAcceptAi.setAttribute("disabled", "true")
    SuggestionModal.showModal()
}

// --API ----
async function postIdea(): Promise<void> {
    const newIdea: NewIdea = {
        title: titleInput.value,
        body: bodyInput.value,
        ProjectName: projectName,
        Topic: topicSelect.value
    }
    if (!validate(newIdea)) return 

    try {
        const formData = new FormData();
        formData.append("Title", titleInput.value);
        formData.append("Body", bodyInput.value);
        formData.append("ProjectName", projectName);
        formData.append("Topic", topicSelect.value);
        
        const files = selectedImages.length > 0
            ? selectedImages
            : Array.from(imagesInput.files ?? []);

        for (const file of files) {
            formData.append("Images", file);
        }
        const response = await fetch(`/api/Ideas/Create`, {
                method: "POST",
                body: formData
        })
        
        if (response.status != 201) {
            //alert("Kon idee niet opslaan")
            //return
        }
        
        const result: ModelResult = await response.json()

        if (response.status === 201) {
            backToIdeas()
            return
        }
        
        if(result.flagged) {
            currentResult = result
            highlightFlaggedFields(result.flaggedFields)
            openFlaggedModal(result)
        } else {
            sessionStorage.setItem('newIdeaTitle', newIdea.title)
            backToIdeas()
        }
    } catch (error) {
        alert("Server fout " + error.message)
    }
}

async function loadTopics(): Promise<void> {
    const response = await fetch(`/api/Ideas/${projectName}/topics`)
    const topics: {value: string}[] = await response.json()
    for (const topic of topics) {
        const option = document.createElement("option")
        option.value = topic.value
        option.text = topic.value
        topicSelect.appendChild(option)
    }
}

async function fetchAiSuggestion(): Promise<void> {
    try {
        const result = await fetch(`/api/Ideas/${projectName}/AiSuggest`, {
                method: "POST",
                headers: {"content-type": "application/json"},
                body: JSON.stringify({
                    title: titleInput.value, 
                    body: bodyInput.value,
                    flaggedFields: currentResult?.flaggedFields ?? []
                })
        })
        
        const data: AiSuggestion = await result.json()

        LoadingSpinner.classList.add("hidden")
        
        if (currentResult?.flaggedFields.includes('title')) {
            SuggestionTitleText.textContent = data.title
            SuggestionTitleWrap.classList.remove("hidden")
        }
        if (currentResult?.flaggedFields.includes('body')) {
            SuggestionBodyText.textContent = data.body
            SuggestionBodyWrap.classList.remove("hidden")
        }
        
        btnAcceptAi.removeAttribute("disabled")
    } catch (error) {
        console.error(error)
        LoadingSpinner.classList.add("hidden")
        SuggestionBodyWrap.classList.remove("hidden")
        SuggestionBodyText.textContent = "Kon AI voorstel niet laden."
    }
}

async function createFlagged(): Promise<void> {
    try {
        const formData = new FormData();
        formData.append("Title", titleInput.value);
        formData.append("Body", bodyInput.value);
        formData.append("ProjectName", projectName);
        formData.append("QualityScore", (currentResult?.qualityScore ?? 0).toString());
        formData.append("Topic", topicSelect.value);
        
        const files = selectedImages.length > 0
            ? selectedImages
            : Array.from(imagesInput.files ?? []);
        for (const file of files) formData.append("Images", file);
        
        await fetch(
            `/api/Ideas/CreateFlagged`, {
                method: "POST",
                body: formData
                });
        SuggestionModal.close()
        sessionStorage.setItem('newIdeaTitle', titleInput.value)
        backToIdeas()
    } catch {
        alert("Server fout")
    }
}
//--Helper functions ----
function handleImageSelect() {
    selectedImages = Array.from(imagesInput.files ?? []);
    handleImagePreview();
}

function handleImagePreview() {
    imagePreview.innerHTML = "";
    for (const file of selectedImages) {
        const reader = new FileReader();
        reader.onload = (e) => {
            const img = document.createElement("img");
            img.src = e.target?.result as string;
            imagePreview.appendChild(img);
        };
        reader.readAsDataURL(file);
    }
}

loadTopics()

// --Events ----
imagesInput.addEventListener("change", handleImageSelect);
imagesBox.addEventListener("click", () => imagesInput.click());

imagesBox.addEventListener("dragover", (e) => {
    e.preventDefault();
    imagesBox.classList.add("dragging");
});
imagesBox.addEventListener("dragleave", () => imagesBox.classList.remove("dragging"));
imagesBox.addEventListener("drop", (e) => {
    e.preventDefault();
    imagesBox.classList.remove("dragging");
    if (!e.dataTransfer?.files) return;
    selectedImages = Array.from(e.dataTransfer.files);
    handleImagePreview();
});

init()