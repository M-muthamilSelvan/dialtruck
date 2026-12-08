
import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { FormsModule } from '@angular/forms';
import { HttpClientModule } from '@angular/common/http';
import { AdminDashboardComponent } from './admin-dashboard.component';
import { AppComponent } from './app.component';
import { AuthComponent } from './auth.component';
import { CustomerDashboardComponent } from './customer-dashboard/customer-dashboard.component';
import { LeadsWorkspaceComponent } from './leads-workspace/leads-workspace.component';

@NgModule({
  declarations: [
    AppComponent,
    AuthComponent,
    AdminDashboardComponent,
    CustomerDashboardComponent,
    LeadsWorkspaceComponent
  ],
  imports: [
    BrowserModule,
    FormsModule,
    HttpClientModule
  ],
  providers: [],
  bootstrap: [AppComponent]
})
export class AppModule {}
