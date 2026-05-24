const minSlider = document.getElementById("minAge") as HTMLInputElement;
const maxSlider = document.getElementById("maxAge") as HTMLInputElement;

const minValue = document.getElementById("minValue") as HTMLSpanElement;
const maxValue = document.getElementById("maxValue") as HTMLSpanElement;
const rangeFill = document.getElementById("rangeFill") as HTMLDivElement;

const titleInput = document.getElementById("TitelInput") as HTMLInputElement;
const bodyInput = document.getElementById("introduction") as HTMLTextAreaElement;

const topicsInput = document.getElementById("topics") as HTMLTextAreaElement;
const themeInput = document.getElementById("ThemeInput") as HTMLSelectElement;

const backBtn = document.getElementById("BackButton") as HTMLButtonElement;
const postBtn = document.getElementById("PostButton") as HTMLButtonElement;

const logoInput = document.getElementById("LogoInput") as HTMLInputElement;
const logoBox = document.getElementById("logoBox") as HTMLDivElement;
const logoPreview = document.getElementById("logoPreview") as HTMLImageElement;

const imagesInput = document.getElementById("ImagesInput") as HTMLInputElement;
const imagesBox = document.getElementById("imagesBox") as HTMLDivElement;
const imagePreview = document.getElementById("imagePreview") as HTMLDivElement;

let selectedImages: File[] = [];

function init() {
    minSlider.addEventListener("input", updateSlider);
    maxSlider.addEventListener("input", updateSlider);

    backBtn.addEventListener("click", back);
    postBtn.addEventListener("click", createProject);

    logoInput.addEventListener("change", handleLogoPreview);
    logoBox.addEventListener("click", () => logoInput.click());

    imagesInput.addEventListener("change", handleImageSelect);
    imagesBox.addEventListener("click", () => imagesInput.click());

    themeInput.addEventListener("change", updateLiveTheme);
    
    imagesBox.addEventListener("dragover", (e) => {
        e.preventDefault();
        imagesBox.classList.add("dragging");
    });

    imagesBox.addEventListener("dragleave", () => {
        imagesBox.classList.remove("dragging");
    });

    imagesBox.addEventListener("drop", (e) => {
        e.preventDefault();
        imagesBox.classList.remove("dragging");

        if (!e.dataTransfer?.files) return;

        selectedImages = Array.from(e.dataTransfer.files);
        handleImagePreview();
    });

    updateSlider();
    updateLiveTheme();
}

function back() {
    window.location.href = `/Platform`;
}

function updateSlider() {
    let min = parseInt(minSlider.value);
    let max = parseInt(maxSlider.value);

    if (min > max) {
        [min, max] = [max, min];
    }

    minValue.textContent = min.toString();
    maxValue.textContent = max.toString();

    const minPercent = ((min - 12) / (30 - 12)) * 100;
    const maxPercent = ((max - 12) / (30 - 12)) * 100;

    rangeFill.style.left = minPercent + "%";
    rangeFill.style.width = (maxPercent - minPercent) + "%";
}

async function createProject() {
    if (titleInput.value == "") {
        return;
    }
    const title = titleInput.value.trim().replace(/\s+/g, "_");
    const formData = new FormData();

    const logoFile = logoInput.files?.[0];

    const files =
        selectedImages.length > 0
            ? selectedImages
            : Array.from(imagesInput.files ?? []);

    formData.append("Title", title);
    formData.append("Introduction", bodyInput.value);
    formData.append("MinAge", minSlider.value);
    formData.append("MaxAge", maxSlider.value);
    formData.append("Theme", themeInput.value);

    const topics = topicsInput.value
        .split(",")
        .map(t => t.trim())
        .filter(t => t.length > 0);

    formData.append("Topics", JSON.stringify(topics));
    
    if (logoFile) {
        formData.append("Logo", logoFile);
    }

    for (const file of files) {
        formData.append("Images", file);
    }
    
    const response = await fetch(`/api/Projects/create`, {
        method: "POST",
        body: formData
    });

    if (response.status != 201) {
        alert("Couldn't make the project");
        return;
    }

    const result = await response.json();

    window.location.href = `/Project/Admin/${encodeURIComponent(result.name)}`;
}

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

function handleLogoPreview() {
    const file = logoInput.files?.[0];
    if (!file) return;

    const reader = new FileReader();

    reader.onload = (e) => {
        logoPreview.src = e.target?.result as string;
        logoPreview.classList.remove("hidden");
    };

    reader.readAsDataURL(file);
}

function updateLiveTheme() {
    const selectedTheme = themeInput.value;
    document.documentElement.setAttribute("data-theme", selectedTheme);
}

init();