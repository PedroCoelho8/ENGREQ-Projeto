import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ValorMedioSubscritoPorEntregaComponent } from './valor-medio-subscrito-por-entrega.component';

describe('ValorMedioSubscritoPorEntregaComponent', () => {
  let component: ValorMedioSubscritoPorEntregaComponent;
  let fixture: ComponentFixture<ValorMedioSubscritoPorEntregaComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ValorMedioSubscritoPorEntregaComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ValorMedioSubscritoPorEntregaComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
