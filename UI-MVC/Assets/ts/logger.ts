export function logInfo(message: string) {
    console.log(JSON.stringify({
        severity: "INFO",
        service: "api",
        env: "prod",
        message,
        timestamp: new Date().toISOString()
    }));
}

export function logError(message: string) {
    console.error(JSON.stringify({
        severity: "ERROR",
        service: "api",
        env: "prod",
        message,
        timestamp: new Date().toISOString()
    }));
}