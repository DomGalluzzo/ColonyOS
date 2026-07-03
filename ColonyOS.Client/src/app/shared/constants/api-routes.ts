const apiBase = '/api';

export const apiRoutes = {
    dashboard: `${apiBase}/dashboard`,
    state: `${apiBase}/state`,
    alerts: `${apiBase}/alerts`,
    tasks: `${apiBase}/tasks`,
    crew: `${apiBase}/crew`
} as const;
