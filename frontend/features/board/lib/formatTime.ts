function pad(value: number): string {
  return String(value).padStart(2, "0");
}

function formatDay(date: Date): string {
  return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}`;
}

export function formatClock(date: Date): string {
  return `${pad(date.getHours())}:${pad(date.getMinutes())}:${pad(date.getSeconds())}`;
}

export function formatTimestamp(iso: string, today: Date): string {
  const date = new Date(iso);
  const day = formatDay(date);

  return day === formatDay(today)
    ? formatClock(date)
    : `${day} ${formatClock(date)}`;
}
