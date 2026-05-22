const dashboardBase = '/api/dashboard';

export const apiRoutes = {
  dashboard: {
    state: `${dashboardBase}/state`,
    alerts: `${dashboardBase}/alerts`,
    tasks: `${dashboardBase}/tasks`,
    crew: `${dashboardBase}/crew`
  }
} as const;
