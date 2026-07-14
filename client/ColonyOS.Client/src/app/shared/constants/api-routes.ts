const apiBase = '/api';

export const apiRoutes = {
    dashboard: `${apiBase}/dashboard`,
    state: `${apiBase}/colonystate`,
    alerts: `${apiBase}/alerts`,
    tasks: `${apiBase}/tasks`,
    crew: `${apiBase}/crew`
} as const;
