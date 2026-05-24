import {NewPlatform} from "../Interfaces";

const nameInput = document.getElementById("PlatformName") as HTMLInputElement
const subdomainInput = document.getElementById("PlatformSubdomain") as HTMLInputElement
const createButton = document.getElementById("CreateButton") as HTMLButtonElement

function init(){
    createButton.addEventListener("click", (e) => {
        e.preventDefault()
        createPlatform()
    })
}

async function createPlatform(): Promise<void> {
    const platform: NewPlatform = {
        name: nameInput.value.trim(),
        subdomain: subdomainInput.value.trim().toLowerCase()
    }

    if (!platform.name || !platform.subdomain) {
        alert("Fill in all fields")
        return
    }

    try {
        const response = await fetch("/api/Platforms/Create", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(platform)
        })

        if (response.ok) {
            const data = await response.json()

            localStorage.setItem("tenantId", data.tenantId)

            window.location.href = "/Owner/Create"
        } else {
            const text = await response.text()
            alert("Error: " + text)
        }

    } catch (err: any) {
        alert("Server error: " + err.message)
    }
}

init()