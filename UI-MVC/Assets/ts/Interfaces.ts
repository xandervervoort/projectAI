export interface SurveyToCreate {
    Type: string;
    ProjectName: string;
    OptIn: boolean;
}

export interface QuestionToCreate {
    Type: string;
    QuestionTitle: string;
    IsRequired: boolean;
    SurveyId: number;
}

export interface QuestionOptionToCreate {
    Value: string;
    QuestionId: number;
}

export interface Question {
    id: number
    questionTitle: string
    type: number
    options?: QuestionOption[]
    answers?: Answer[]
    optIn?: boolean
    images?: { url: string; altText: string } []
}

export interface QuestionOption {
    id: number
    value: string
}

export interface Answer {
    value: string
    questionId: number
}

export interface NewContact {
    Email: string
}

export interface NewPlatform {
    name: string
    subdomain: string
}

export interface CreateProject {
    title: string;
    introduction: string;
    minAge: number;
    maxAge: number;
}

export interface Project {
    id: number;
    name: string;
    state: string;
    createdAt: string;
    endDate: string;
    lastChanged: string;
    ideasCount: number;
    participants: number;
}

export interface UpdateProjectState {
    Id: number
    State: string
}

export interface Platform {
    id: number;
    name: string;
    companyName: string;
    subdomain: string;
}


export interface ProjectSurvey {
    id : number
    name : string
    state : string
    survey : SurveyQuestion[]
}

export interface SurveyQuestion {
    id: number
    type: string
    questions : Question[]
}

export interface ChatResponse {
    reply: string;
    questionId: string;
    done: boolean;
    answers: Record<number, string>
}
export interface Survey {
    id: number
    type: string
    questions : QuestionTypeString[]
    optIn: boolean
}

export interface QuestionTypeString {
    id: number
    questionTitle: string
    type: string
    options?: QuestionOption[]
}

export interface PutSurvey {
    Type: string;
    OptIn: boolean;
}

export interface PutQuestion {
    QuestionTitle: string
    Id: number
}

export interface QuestionToCreateTestMetEdit {
    Type: string;
    QuestionTitle: string;
    IsRequired: boolean;
    SurveyId: number;
    ClientId: string;
}

export interface AnswerPostQuestion {
    id: number;
    clientId: string;
}

export interface PutOption {
    Id: number;
    Value: string;
}

export interface ProjectDetail {
    name: string;
    introduction: string;
    logoUrl?: string;
    images: { url: string; altText: string }[];
}

export interface NewIdea {
    title: string
    body: string
    ProjectName: string,
    Topic: string
}

export interface ModelResult {
    flagged: boolean
    original: boolean
    qualityScore: number
    titleTip: string | null
    bodyTip: string | null
    flaggedFields: ('title' | 'body')[]
    titleReasons: string[]
    bodyReasons: string[]
}

export interface AiSuggestion {
    title: string | null
    body: string | null
}

export interface Emoji {
    id: number;
    name: string;
    count: number;
}

export interface FlaggedIdea {
    id: number;
    title: string;
    body: string;
    topic: string;
    topicDescription: string;
    postedAt: string;
    aiFlagged: boolean;
    visible: boolean;
    qualityScoreAi: number;
}

export interface Topic {
    value: string;
}

export interface Idea {
    id: number;
    title: string;
    body: string;
    aiFlagged: boolean;
    topic: string;
    topicDescription: string;
    postedAt: string;
    images?: {url: string; altText: string}[];
}