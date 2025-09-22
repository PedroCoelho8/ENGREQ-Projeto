import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CriarOfertaCabazComponent } from './criar-oferta-cabaz.component';

describe('CriarOfertaCabazComponent', () => {
  let component: CriarOfertaCabazComponent;
  let fixture: ComponentFixture<CriarOfertaCabazComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CriarOfertaCabazComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CriarOfertaCabazComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
