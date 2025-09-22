import { ComponentFixture, TestBed } from '@angular/core/testing';

import { EntregasPorDataComponent } from './entregas-por-data.component';

describe('EntregasPorDataComponent', () => {
  let component: EntregasPorDataComponent;
  let fixture: ComponentFixture<EntregasPorDataComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EntregasPorDataComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(EntregasPorDataComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
