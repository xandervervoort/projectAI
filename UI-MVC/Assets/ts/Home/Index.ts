import {Platform} from "../Interfaces";
const newOwnerButton = document.getElementById('NewOwner') as HTMLButtonElement;
const newTenantButton = document.getElementById('NewTenant') as HTMLButtonElement;
const platformFillDiv = document.getElementById('PlatformFill') as HTMLDivElement;

function initHome(): void {

    setupButtons();
    loadPlatforms();
}

function setupButtons(): void {

    if (newOwnerButton) {
        newOwnerButton.addEventListener('click', () => {
            window.location.href = `/Owner/Create`;
        });
    }

    if (newTenantButton) {
        newTenantButton.addEventListener('click', () => {
            window.location.href = `/Platform/Create`;
        });
    }
}

async function loadPlatforms(): Promise<void> {

    const response = await fetch(`/api/Homes/GetAllPlatforms`);

    if (!response.ok) {
        console.error("Failed to fetch platforms:", response.status, response.statusText);
        return;
    }

    const platforms: Platform[] = await response.json();

    platformFillDiv.innerHTML = "";

    for (const platform of platforms) {

        const card = document.createElement("div");
        card.classList.add("platform-card");

        card.innerHTML = `
            <div class="card-top">
                <h2>${platform.name}</h2>
            </div>

            <div class="card-meta">
                <span>🏢 ${platform.companyName}</span>
            </div>

            <hr />

            <div class="card-actions">
                <button class="open-btn">Open Platform</button>
            </div>

            <div class="card-link">
                <strong>Subdomain:</strong> ${platform.subdomain}
            </div>
            </div>
        `;

        card.querySelector(".open-btn")?.addEventListener("click", (e) => {
            e.stopPropagation();

            const { protocol, hostname, port } = window.location;
            const domainParts = hostname.split(".").slice(1).join(".");

            const newHost = `${platform.subdomain}.${domainParts}`;
            const fullHost = port ? `${newHost}:${port}` : newHost;

            window.location.href = `${protocol}//${fullHost}`;
        });

        platformFillDiv.appendChild(card);
    }
}

initHome();