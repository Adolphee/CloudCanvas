export interface NavItem {
  label: string;
  path: string;
  icon: string;
  requiresAuth: boolean;
}

export const NAV_ITEMS: readonly NavItem[] = [
  { label: 'Home', path: '/', icon: 'home', requiresAuth: false },
  { label: 'Profile', path: '/profile', icon: 'person', requiresAuth: true },
];