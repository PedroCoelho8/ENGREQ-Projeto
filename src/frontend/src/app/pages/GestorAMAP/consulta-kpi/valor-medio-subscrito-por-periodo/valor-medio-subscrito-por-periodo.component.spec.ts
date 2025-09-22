import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ValorMedioSubscritoPorPeriodoComponent } from './valor-medio-subscrito-por-periodo.component';

describe('ValorMedioSubscritoPorPeriodoComponent', () => {
  let component: ValorMedioSubscritoPorPeriodoComponent;
  let fixture: ComponentFixture<ValorMedioSubscritoPorPeriodoComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ValorMedioSubscritoPorPeriodoComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ValorMedioSubscritoPorPeriodoComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
