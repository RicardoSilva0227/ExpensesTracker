import { ChangeDetectionStrategy, Component, OnInit, computed, inject, input, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { FormField, form, maxLength, pattern, required, submit } from '@angular/forms/signals';
import { CategoryKind } from '../../api/models';
import { CategoriesStore } from './categories.store';

interface CategoryFormModel {
  name: string;
  kind: CategoryKind;
  icon: string;
  /** #rrggbb, or '' for none */
  color: string;
}

@Component({
  selector: 'app-category-form-page',
  imports: [FormField, RouterLink],
  templateUrl: './category-form.page.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
  styles: `
    .color-row { display: flex; gap: 0.6rem; align-items: center; }
    .color-row input[type='color'] { width: 3rem; padding: 0.2rem; height: 2.4rem; }
  `,
})
export class CategoryFormPage implements OnInit {
  private readonly store = inject(CategoriesStore);
  private readonly router = inject(Router);

  readonly id = input<string>();
  protected readonly isEdit = computed(() => !!this.id());
  protected readonly loaded = signal(false);

  protected readonly model = signal<CategoryFormModel>({ name: '', kind: 'Expense', icon: '', color: '' });

  protected readonly categoryForm = form(this.model, (p) => {
    required(p.name, { message: 'Name is required.' });
    maxLength(p.name, 100, { message: 'At most 100 characters.' });
    maxLength(p.icon, 50, { message: 'At most 50 characters.' });
    pattern(p.color, /^(#[0-9a-fA-F]{6})?$/, { message: 'Use a colour like #08d9d6.' });
  });

  async ngOnInit(): Promise<void> {
    const id = this.id();
    if (id) {
      await this.store.load();
      const c = this.store.byId().get(Number(id));
      if (c) this.model.set({ name: c.name, kind: c.kind, icon: c.icon ?? '', color: c.color ?? '' });
    }
    this.loaded.set(true);
  }

  protected onColor(event: Event): void {
    const color = (event.target as HTMLInputElement).value;
    this.model.update((m) => ({ ...m, color }));
  }

  protected clearColor(): void {
    this.model.update((m) => ({ ...m, color: '' }));
  }

  protected async save(event: Event): Promise<void> {
    event.preventDefault();
    await submit(this.categoryForm, async () => {
      const m = this.model();
      const body = { name: m.name.trim(), kind: m.kind, icon: m.icon.trim() || null, color: m.color || null };
      const id = this.id();
      try {
        if (id) await this.store.update(Number(id), body);
        else await this.store.create(body);
      } catch {
        return undefined; // the error interceptor already showed the message
      }
      await this.router.navigate(['/categories']);
      return undefined;
    });
  }
}
