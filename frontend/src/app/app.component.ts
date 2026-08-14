import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet],
  template: `
    <div class="bg-zinc-950 text-white min-h-screen">
      <router-outlet />
    </div>
  `,
})
export class AppComponent {
  title = 'Nacho.Music';
}
