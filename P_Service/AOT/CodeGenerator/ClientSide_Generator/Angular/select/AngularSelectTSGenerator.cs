
using P_DAL;
using P_Model;
using P_Service.GeneralService;
using P_Service.Report.Entity;
using P_Service.Report.EntityField;
using Stimulsoft.Css;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using static Stimulsoft.Report.StiRecentConnections;

namespace P_Service.AOT.CodeGenerator.ClientSide_Generator.Angular
{
    public class AngularSelectTSGenerator
    {
        private readonly RequestContext _request;

        public AngularSelectTSGenerator(RequestContext request)
        {
            _request = request;
            DapperDALObj = new DapperDAL(request);
            GeneralToolsObj = new GeneralTools(request);
        }
        private DapperDAL DapperDALObj;
        private GeneralTools GeneralToolsObj;

        public async Task<mdlResponse<List_SelectModel_Entity>> Generat(
            List_SelectModel_Entity entity,
            List<List_SelectModel_EntityField> entityFields)
        {
            string mainPath = await GeneralToolsObj.GetProjectPath();

            // مسیر پوشه کامپوننت
            string componentPath = Path.Combine(
                mainPath,
                "P_UI",
                "ClientApp",
                "src",
                "app",
                "features",
                entity.ModuleFolderNameLower,
                entity.EntityEnNameLower,
                "ui",
                $"{entity.EntityEnNameLower}-select"
            );

            // ایجاد پوشه در صورت عدم وجود
            Directory.CreateDirectory(componentPath);

            // تولید کد TypeScript
            string ts = GenerateSelectTs(entity);

            // مسیر فایل TypeScript
            string tsFilePath = Path.Combine(
                componentPath,
                $"{entity.EntityEnNameLower}-select.component.ts"
            );

            // ذخیره فایل
            await File.WriteAllTextAsync(
                tsFilePath,
                ts,
                new UTF8Encoding(false)
            );

            return new mdlResponse<List_SelectModel_Entity>()
            {
                ResultTypeCode = 0,
                SelectedList = new List<List_SelectModel_Entity>()
                {
                    entity
                }
            };
        }


        private string GenerateSelectTs(List_SelectModel_Entity entity)
        {
            string entityClassName =
                $"{entity.EntityEnNameUpper}SelectComponent";

            string serviceClassName =
                $"{entity.EntityEnNameUpper}Service";

            string entityNameLower = entity.EntityEnNameLower;
            string entityNameUpper = entity.EntityEnNameUpper;

            var ts = new StringBuilder();

            ts.AppendLine($$$"""
import {Component, EventEmitter, Input, Output, OnInit} from '@angular/core';
import {{{{serviceClassName}}}} from '../../services/{{{entityNameLower}}}.service';
import {SfnSelectBoxComponent} from '../../../../../shared/components/sfn-select-box/sfn-select-box.component';

@Component({
  selector: '{{{entityNameLower}}}-select',
  standalone: true,
  imports: [SfnSelectBoxComponent],
  templateUrl: './{{{entityNameLower}}}-select.component.html',
  styleUrl: './{{{entityNameLower}}}-select.component.css'
})
export class {{{entityClassName}}} implements OnInit {

  constructor(
    private {{{entityNameLower}}}Service: {{{serviceClassName}}}
  ) {}

  // ---------------------------------------------------------
  // Select
  // ---------------------------------------------------------

  @Input() displayExpr: string = '{{{entityNameLower}}}Name';
  @Input() valueExpr: string = 'recordID';
  @Input() ngModelValue: any = null;

  @Output() ngModelValueChange = new EventEmitter<any>();

  // ---------------------------------------------------------
  // Filter
  // ---------------------------------------------------------

  /**
   * فیلتر اولیه برای Add
   */
  @Input() filterModel: any = {};

  // ---------------------------------------------------------
  // State
  // ---------------------------------------------------------

  @Input() disabled: boolean = false;

  apiUrl: string = '';

  selectedItem: any = null;

  // ---------------------------------------------------------
  // Events
  // ---------------------------------------------------------

  @Output() onSelected = new EventEmitter<object>();
  @Output() onChanged = new EventEmitter<object>();

  // ---------------------------------------------------------
  // Init
  // ---------------------------------------------------------

  ngOnInit(): void {
    this.apiUrl = this.{{{entityNameLower}}}Service.listUrl;
  }

  // ---------------------------------------------------------
  // Edit
  // ---------------------------------------------------------

  edit(): void {
    debugger;

    if (this.ngModelValue == null) {
      return;
    }

    const mainModelFilter = {
      recordID: this.ngModelValue
    };

    this.{{{entityNameLower}}}Service
      .get{{{entityNameUpper}}}List(mainModelFilter)
      .then((data: any) => {
        if (data?.selectedList?.length > 0) {
          this.{{{entityNameLower}}}Service.showForm(
            data.selectedList[0],
            null,
            false
          );
        }
      });
  }

  // ---------------------------------------------------------
  // Add
  // ---------------------------------------------------------

  add(): void {
    debugger;

    /**
     * کپی مستقل از filterModel
     * تا object اصلی parent تغییر نکند.
     */
    const mainModelFilter = {
      ...this.filterModel
    };

    this.{{{entityNameLower}}}Service.showForm(
      mainModelFilter,
      null,
      false
    );
  }

}
""");

            return ts.ToString();
        }

    }
}
