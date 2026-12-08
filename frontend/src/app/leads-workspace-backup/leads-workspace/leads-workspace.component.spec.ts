import { ComponentFixture, TestBed } from '@angular/core/testing';

import { LeadsWorkspaceComponent } from './leads-workspace.component';

describe('LeadsWorkspaceComponent', () => {
  let component: LeadsWorkspaceComponent;
  let fixture: ComponentFixture<LeadsWorkspaceComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [LeadsWorkspaceComponent]
    });
    fixture = TestBed.createComponent(LeadsWorkspaceComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
