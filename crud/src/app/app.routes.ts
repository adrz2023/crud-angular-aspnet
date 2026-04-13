import { Routes } from '@angular/router';
import { MobileComponent } from './mobile/mobile.component';

export const routes: Routes = [
  { path: '', redirectTo: '/mobiles', pathMatch: 'full' },
  { path: 'mobiles', component: MobileComponent }
];
