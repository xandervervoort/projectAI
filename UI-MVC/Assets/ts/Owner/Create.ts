interface NewOwner {
    name: string
    email: string
    password: string
    tenantId: string
}

const companyEmailInput = document.getElementById("CompanyEmailInput") as HTMLInputElement;
const companyNameInput = document.getElementById("CompanyNameInput") as HTMLInputElement
const companyPasswordInput = document.getElementById("CompanyPasswordInput") as HTMLInputElement
const confirmPasswordInput = document.getElementById("ConfirmPasswordInput") as HTMLInputElement
const platformInput = document.getElementById("PlatformInput") as HTMLInputElement

const backButton = document.getElementById("BackButton") as HTMLButtonElement
const postButton = document.getElementById("PostButton") as HTMLButtonElement

const tenantId = localStorage.getItem("tenantId")!

const newOwner: NewOwner = {
    name: companyNameInput.value.trim(),
    email: companyEmailInput.value.trim(),
    password: companyPasswordInput.value,
    tenantId: tenantId
}

function back(): void {
    window.location.href =
        `/`
}

function validate(owner: NewOwner): boolean {
    if(! owner.name || !owner.email || !owner.password) {
        alert("Please fill in name, email, and password.")
        return false
    }
    if (!isValidEmail(owner.email)) {
        alert("Please enter a valid email address.")
        return false
    }
    if(owner.password.length < 8) {
        alert("Password must be at least 8 characters long.")
        return false
    }
    if (!/[A-Z]/.test(owner.password)) {
        alert("Password must contain at least 1 uppercase letter.")
        return false
    }
    
    if (!/[a-z]/.test(owner.password)) {
        alert("Password must contain at least 1 lowercase letter.")
        return false
    }
    
    if (!/[0-9]/.test(owner.password)) {
        alert("Password must contain at least 1 number.")
        return false
    }
    
    if (!/[!@#$%^&*(),.?":{}|<>]/.test(owner.password)) {
        alert("Password must contain at least 1 special character.")
        return false
    }

    if(owner.password !== confirmPasswordInput.value){
        alert("Passwords do not match.");
        return false;
    }
    return true
}
function isValidEmail(email: string): boolean {
    const regex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/
    return regex.test(email)
}

async function postOwner(): Promise<void> {
    const newOwner: NewOwner = {
        name: companyNameInput.value.trim(),
        email: companyEmailInput.value.trim(),
        password: companyPasswordInput.value,
        tenantId: tenantId
    }

    if (!validate(newOwner)) return

    try {
        const response = await fetch(
            `/api/Owners/Create`,
            {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify(newOwner)
            }
        )
        
        if (response.ok) {
            alert("Owner created successfully! Check your email to confirm.");
            window.location.href = `/`;
        }
        else {
            const text = await response.text()
            console.error("ERROR:", text)
            alert("Couldn't save owner: " + text)
        }

    } catch (error) {
        console.error(error)
        alert("Server error: " + error.message)
    }
}


backButton.addEventListener("click", back)
postButton.addEventListener("click", async (e) => {
    e.preventDefault(); // voorkomt dat de pagina refresh
    await postOwner();
});