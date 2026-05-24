import { ProjectDetail } from "../Interfaces";

const path: string = window.location.pathname;
const segments: string[] = path.split('/').filter(seg => seg !== '');
const projectName: string | undefined = segments[1]

const welcomeMessage = document.getElementById('Welcome') as HTMLHeadingElement | null;
const introductionMessage = document.getElementById('Introduction') as HTMLParagraphElement | null;
const mediaContainer = document.getElementById('MediaContainer') as HTMLDivElement | null;
const logo = document.getElementById("ProjectLogo") as HTMLImageElement | null;

function init(){
    getProject()
}

async function getProject(): Promise<void> {
    if (!projectName) {
        console.error("Project name not found in URL");
        return;
    }

    try {
        const response: Response = await fetch(`/api/projects/${projectName}`, {
            method: 'GET',
            headers: {
                'Accept': 'application/json',
            }
        });

        if (response.status !== 200) {
            console.error("Failed to fetch project:", response.status);
            return;
        }

        const projectDetail: ProjectDetail = await response.json();

        if (welcomeMessage) {
            welcomeMessage.textContent = `Welcome to ${projectDetail.name}!`;
        }

        if (introductionMessage) {
            introductionMessage.textContent = projectDetail.introduction;
        }
        
        if (mediaContainer && projectDetail.images?.length) {
            projectDetail.images.forEach(imgData => {
                const img = document.createElement("img");

                img.src = imgData.url;
                img.alt = imgData.altText;
                img.className = "gallery-item";

                mediaContainer.appendChild(img);
            });
        }
        
        if (logo && projectDetail.logoUrl) {
            logo.src = projectDetail.logoUrl;
            logo.alt = projectDetail.name;
        }

    } catch (error) {
        console.error("Error fetching project:", error);
    }
}

init();