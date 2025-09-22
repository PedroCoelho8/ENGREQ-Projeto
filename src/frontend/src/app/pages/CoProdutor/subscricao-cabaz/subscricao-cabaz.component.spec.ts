import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SubscricaoCabazComponent } from './subscricao-cabaz.component';

describe('SubscricaoCabazComponent', () => {
  let component: SubscricaoCabazComponent;
  let fixture: ComponentFixture<SubscricaoCabazComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SubscricaoCabazComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(SubscricaoCabazComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
