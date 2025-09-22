import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { ProdutoModel } from '../../../../models/produto.model';
import { MultiSelectModule } from 'primeng/multiselect';
import { CommonModule } from '@angular/common';
import { ButtonModule } from 'primeng/button';
import { DropdownModule } from 'primeng/dropdown';
import { CardModule } from 'primeng/card';
import { InputNumberModule } from 'primeng/inputnumber';
import { InputTextModule } from 'primeng/inputtext';
import { ProdutorService } from '../../../../services/produtor.service';
import { LoginService } from '../../../../services/login.service';
import { MessageService } from 'primeng/api';
import { TableModule } from 'primeng/table';
import { CatalogoService } from '../../../../services/catalogo.service';
import { Router } from '@angular/router';


@Component({
  selector: 'app-adicionar-cabaz',
  standalone: true,
  imports: [MultiSelectModule, FormsModule,
    ReactiveFormsModule, CommonModule,
    ButtonModule, DropdownModule,
    CardModule, InputNumberModule,
    InputTextModule, TableModule],
  templateUrl: './adicionar-cabaz.component.html',
  styleUrl: './adicionar-cabaz.component.scss'
})
export class AdicionarCabazComponent implements OnInit{
  produtos: ProdutoModel[] = [];
  selectedProdutos: ProdutoModel[] = []; 
  cabazForm!: FormGroup;
  catalogoId!: string;

  constructor(private fb: FormBuilder,
    private produtorService: ProdutorService,
    private loginService: LoginService,
    private messageService: MessageService,
    private catalogoServie: CatalogoService,
    private router: Router
  ) {
    this.cabazForm = this.fb.group({
      nome: ['', Validators.required],
      descricao: ['', Validators.required],
      preco: [null, [Validators.required, Validators.min(0)]],
      // unidadeMedida: ['', [Validators.required]]
      // produtos: [[], Validators.required],
    });
  }

  ngOnInit(): void {
    this.produtorService.getCatalogo(this.loginService.logedProdutor!.id).subscribe({
      next: (response) => {
        this.catalogoId = response.id;
        this.produtos = response.produtos;
      },
      error: (error) => {
        this.messageService.add({ severity: 'error', summary: 'Erro', detail: 'Erro ao fazer login' });
      },
    });
  }

  criarCabaz() {
      const formData = {...this.cabazForm.value};

      this.catalogoServie.createCabaz(this.catalogoId,formData,this.selectedProdutos.map(sp => sp.id)).subscribe({
        next: (response) => {
          this.messageService.add({ severity: 'success', summary: 'Sucesso', detail: 'Cabaz de produtos criado com sucesso' });
          this.navigateTo('catalogo');
        },
        error: (error) => {
          this.messageService.add({ severity: 'error', summary: 'Erro', detail: 'Erro ao criar cabaz de produtos' });
        },
      });
  }

  navigateTo(route: string): void {
    this.router.navigate([route]);
  }
}
