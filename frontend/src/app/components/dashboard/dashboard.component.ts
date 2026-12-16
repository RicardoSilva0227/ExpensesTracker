// import { Component } from '@angular/core';

// @Component({
//   selector: 'app-dashboard',
//   imports: [],
//   templateUrl: './dashboard.component.html',
//   styleUrl: './dashboard.component.css'
// })
// export class DashboardComponent {

// }

import { ChangeDetectionStrategy, Component, computed, signal } from '@angular/core';
import { CurrencyPipe, DatePipe } from '@angular/common';

interface Expense {
  id: number;
  date: string; // yyyy-MM-dd
  description: string;
  category: string;
  amount: number;
}

type PresetKey = '7d' | '30d' | 'month';

const iso = (d: Date) =>
  `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}-${String(d.getDate()).padStart(2, '0')}`;

const daysAgo = (n: number) => {
  const d = new Date();
  d.setDate(d.getDate() - n);
  return iso(d);
};

function presetRange(key: PresetKey): { from: string; to: string } {
  const today = new Date();
  const start = new Date(today);

  if (key === '7d') start.setDate(today.getDate() - 6);
  else if (key === '30d') start.setDate(today.getDate() - 29);
  else start.setDate(1);

  return { from: iso(start), to: iso(today) };
}

// Placeholder data: replace with real data when the backend is ready.
const MOCK_EXPENSES: Expense[] = [
  { id: 1, date: daysAgo(0),  description: 'Supermarket',      category: 'Groceries',     amount: 54.2 },
  { id: 2, date: daysAgo(1),  description: 'Metro pass',       category: 'Transport',     amount: 40.0 },
  { id: 3, date: daysAgo(3),  description: 'Netflix',          category: 'Subscriptions', amount: 11.99 },
  { id: 4, date: daysAgo(5),  description: 'Dinner out',       category: 'Food',          amount: 32.5 },
  { id: 5, date: daysAgo(9),  description: 'Electricity bill', category: 'Utilities',     amount: 78.4 },
  { id: 6, date: daysAgo(14), description: 'Pharmacy',         category: 'Health',        amount: 18.9 },
  { id: 7, date: daysAgo(20), description: 'Supermarket',      category: 'Groceries',     amount: 61.75 },
  { id: 8, date: daysAgo(27), description: 'Gym',              category: 'Health',        amount: 29.9 },
  { id: 9, date: daysAgo(45), description: 'Headphones',       category: 'Shopping',      amount: 59.0 },
];

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CurrencyPipe, DatePipe],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DashboardComponent {
  readonly presets: { key: PresetKey; label: string }[] = [
    { key: '7d', label: '7 days' },
    { key: '30d', label: '30 days' },
    { key: 'month', label: 'This month' },
  ];

  // The date range drives everything below.
  readonly from = signal(presetRange('30d').from);
  readonly to = signal(presetRange('30d').to);

  // Placeholder for the current account balance.
  readonly balance = signal(1250.75);

  readonly activePreset = computed(
    () =>
      this.presets.find(p => {
        const r = presetRange(p.key);
        return r.from === this.from() && r.to === this.to();
      })?.key ?? null,
  );

  // Latest first, filtered by the range.
  readonly rows = computed(() =>
    MOCK_EXPENSES.filter(e => e.date >= this.from() && e.date <= this.to()).sort(
      (a, b) => b.date.localeCompare(a.date) || b.id - a.id,
    ),
  );

  readonly totalSpent = computed(() => this.rows().reduce((sum, e) => sum + e.amount, 0));

  applyPreset(key: PresetKey): void {
    const r = presetRange(key);
    this.from.set(r.from);
    this.to.set(r.to);
  }

  setFrom(value: string): void {
    if (value && value <= this.to()) this.from.set(value);
  }

  setTo(value: string): void {
    if (value && value >= this.from()) this.to.set(value);
  }
}