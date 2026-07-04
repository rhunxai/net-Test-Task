// Date.toISOString() converts to UTC first, which rolls the date back a day
// in any timezone ahead of UTC. Build the yyyy-MM-dd string from local parts instead.
export function toIsoDate(date: Date): string {
  const year = date.getFullYear();
  const month = String(date.getMonth() + 1).padStart(2, '0');
  const day = String(date.getDate()).padStart(2, '0');
  return `${year}-${month}-${day}`;
}

// new Date('2026-07-10') parses as UTC midnight, which can render as the
// previous day locally. Parse the parts and build a local date instead.
export function fromIsoDate(value: string): Date {
  const [year, month, day] = value.split('-').map(Number);
  return new Date(year, month - 1, day);
}
