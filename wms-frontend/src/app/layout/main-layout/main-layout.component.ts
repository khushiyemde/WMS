import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { MatSidenavModule } from '@angular/material/sidenav';
import { SidebarComponent } from '../sidebar/sidebar.component';
import { HeaderComponent } from '../header/header.component';

@Component({
  selector: 'app-main-layout',
  standalone: true,
  imports: [RouterOutlet, MatSidenavModule, SidebarComponent, HeaderComponent],
  template: `
    <mat-sidenav-container style="height:100vh;background:#e0e1dd">
    <mat-sidenav mode="side" opened style="width:240px;background:#1b263b;border:none">
      <app-sidebar></app-sidebar>
    </mat-sidenav>
    <mat-sidenav-content style="display:flex;flex-direction:column;background:#e0e1dd">
      <app-header></app-header>
      <div style="padding:28px;flex:1;overflow:auto;background:#e0e1dd">
        <router-outlet></router-outlet>
      </div>
    </mat-sidenav-content>
  </mat-sidenav-container>
  `
})
export class MainLayoutComponent {}