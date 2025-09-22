import { Component, OnInit } from '@angular/core';
import { PanelModule } from 'primeng/panel';
import { AvatarModule } from 'primeng/avatar';
import { CardModule } from 'primeng/card';
import { LoginService } from '../../../services/login.service';
import { Role } from '../../../models/Constant/role.constant';

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [PanelModule, AvatarModule, CardModule],
  templateUrl: './profile.component.html',
  styleUrl: './profile.component.scss'
})
export class ProfileComponent implements OnInit{
  user = {
    name: 'John Doe',
    email: 'john.doe@example.com',
    iban: 'GB29 NWBK 6016 1331 9268 19',
    phone: '+351 912345678'
  };

  account = {
    balance: '€10,00'
  };

  constructor(
      private loginService: LoginService,
  ) {}

  ngOnInit(): void {
    switch(this.loginService.role) {
      case Role.Produtor:
        this.setProdutorAsUser()
        break;
      case Role.CoProdutor:
        this.setCoprodutorAsUser()
        break;
      case Role.Gestor:
        this.setGestorAsUser();
        break;
    }
  }

  setProdutorAsUser() {
    var produtor = this.loginService.logedProdutor;
    this.user = {
      name : produtor!.nome,
      email : produtor!.email,
      iban : produtor!.iban,
      phone : produtor!.numeroTelefone
    }

    this.account = {
      balance : "N/A"
    }
  }

  setCoprodutorAsUser() {
    var coprodutor = this.loginService.logedCoprodutor;
    console.log(coprodutor);
    this.user = {
      name : coprodutor!.nome,
      email : coprodutor!.email,
      iban : coprodutor!.iban,
      phone : coprodutor!.numeroTelefone
    }

    this.account = {
      balance : coprodutor!.contaCorrente.saldo.toFixed(2)
    }
  }

  setGestorAsUser() {
    var gestor = this.loginService.logedGestor;
    this.user = {
      name : gestor!.nome,
      email : "N/A",
      iban : "N/A",
      phone : "N/A"
    }

    this.account = {
      balance : "N/A"
    }
  }
}
