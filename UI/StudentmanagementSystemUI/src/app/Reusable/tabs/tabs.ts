import { Component, Input, output,EventEmitter, Output } from '@angular/core';

@Component({
  selector: 'app-tabs',
  imports: [],
  templateUrl: './tabs.html',
  styleUrl: './tabs.css',
})
export class Tabs {
  @Input() tabList:string[]=[];
  @Output() onTabClicked=new EventEmitter<string>();

  onTabChange(tabName:string){
    this.onTabClicked.emit(tabName);
  }
}
