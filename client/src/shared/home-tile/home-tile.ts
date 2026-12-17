import { ChangeDetectionStrategy, Component, input } from '@angular/core';

@Component({
  selector: 'app-home-tile',
  imports: [],
  templateUrl: './home-tile.html',
  styleUrl: './home-tile.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class HomeTile {
  icon = input<string>();
  title = input<string>();
  description = input<string>();
}
