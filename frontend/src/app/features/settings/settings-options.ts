/** Choices shown on the settings page. */
export const TIMEZONES: readonly { value: string; label: string }[] = [
  { value: 'UTC', label: 'UTC' },
  { value: 'Europe/Lisbon', label: 'Europe/Lisbon' },
  { value: 'Europe/London', label: 'Europe/London' },
  { value: 'Europe/Madrid', label: 'Europe/Madrid' },
  { value: 'Europe/Paris', label: 'Europe/Paris' },
  { value: 'Europe/Berlin', label: 'Europe/Berlin' },
  { value: 'Europe/Athens', label: 'Europe/Athens' },
  { value: 'America/New_York', label: 'America/New_York' },
  { value: 'America/Chicago', label: 'America/Chicago' },
  { value: 'America/Los_Angeles', label: 'America/Los_Angeles' },
  { value: 'America/Sao_Paulo', label: 'America/Sao_Paulo' },
  { value: 'Asia/Tokyo', label: 'Asia/Tokyo' },
  { value: 'Australia/Sydney', label: 'Australia/Sydney' },
];

export const DATE_FORMATS: readonly { value: string; label: string }[] = [
  { value: 'dd/MM/yyyy', label: 'dd/MM/yyyy — 31/01/2026' },
  { value: 'yyyy-MM-dd', label: 'yyyy-MM-dd — 2026-01-31' },
  { value: 'MM/dd/yyyy', label: 'MM/dd/yyyy — 01/31/2026' },
  { value: 'dd-MM-yyyy', label: 'dd-MM-yyyy — 31-01-2026' },
  { value: 'dd.MM.yyyy', label: 'dd.MM.yyyy — 31.01.2026' },
  { value: 'd MMM yyyy', label: 'd MMM yyyy — 31 Jan 2026' },
];

export const PAGE_SIZES: readonly number[] = [10, 20, 25, 50, 100];
