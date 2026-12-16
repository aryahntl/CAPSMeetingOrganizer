
import {
    HttpClient,
    HttpHeaders,
    HttpParams
} from '@angular/common/http';

import {
    Inject,
    Injectable
} from '@angular/core';
import { environment } from '../../environments/environment';

import { Observable } from 'rxjs';

@Injectable({
    providedIn: 'root'
})
export class Api {

    public capsLoginURL: string;
    public baseURL: string;
    httpClient: HttpClient;

    constructor(http: HttpClient) {
        this.baseURL = environment.apiUrl;
        this.capsLoginURL = environment.capsLoginUrl;
        this.httpClient = http;
    }

    // ==========================================
    // COMMON POST API
    // ==========================================

    postUrlData(urlextension: string, body: any): Observable<any> {

        return this.httpClient.post(
            this.baseURL + urlextension,
            body,
            {
                headers: new HttpHeaders({
                    'Content-Type': 'application/json'
                })
            }
        );
    }

    // Live 

        capsAIpostUrlData(urlextension: string, body: any): Observable<any> {

        return this.httpClient.post(
            this.capsLoginURL + urlextension,
            body,
            {
                headers: new HttpHeaders({
                    'Content-Type': 'application/json'
                })
            }
        );
    }

    // ==========================================
    // POST API WITH QUERY PARAMETERS
    // ==========================================

    postUrlDataWithParams(
        urlextension: string,
        body: any,
        params: HttpParams
    ): Observable<any> {

        return this.httpClient.post(
            this.baseURL + urlextension,
            body,
            {
                headers: new HttpHeaders({
                    'Content-Type': 'application/json'
                }),
                params: params
            }
        );
    }

    // ==========================================
    // POST API WITHOUT EXPLICIT JSON HEADERS
    // ==========================================

    postUrlDataByImage(
        urlextension: string,
        body: any
    ): Observable<any> {

        return this.httpClient.post(
            this.baseURL + urlextension,
            body
        );
    }

    // ==========================================
    // GET API
    // ==========================================

    getUrlData(urlextension: string): Observable<any> {

        return this.httpClient.get(
            this.baseURL + urlextension
        );
    }

    // ==========================================
    // GET API WITH QUERY PARAMETERS
    // ==========================================

    getUrlDataWithParams(
        urlextension: string,
        params: HttpParams
    ): Observable<any> {

        return this.httpClient.get(
            this.baseURL + urlextension,
            { params: params }
        );
    }

    // ==========================================
    // EMAIL
    // ==========================================

    postEmail(
        urlextension: string,
        body: any
    ): Observable<any> {

        return this.httpClient.post(
            this.baseURL + urlextension,
            body,
            {
                headers: new HttpHeaders({
                    'Content-Type': 'application/json'
                })
            }
        );
    }

    sendEmail(
        fromEmail: string,
        emailTo: string,
        subject: string,
        body: string,
        ccEmail?: string,
        fileUrl?: string,
        emailMessageID?: string
    ): Observable<any> {

        const emailData = {
            FromAddress: fromEmail,
            EmailToAddress: emailTo,
            Subject: subject,
            Body: body,
            CcAddress: ccEmail || '',
            FileUrl: fileUrl || '',
            EmailMessageID: emailMessageID
        };

        return this.postUrlData('SendEmail', emailData);
    }

    // ==========================================
    // FILE UPLOAD
    // ==========================================

    uploadFiles(
        files: File[],
        entityType: string,
        entityID: number,
        filePurpose: string
    ): Observable<any> {

        const formData = new FormData();

        files.forEach(file => {
            formData.append('file', file, file.name);
        });

        formData.append('entityType', entityType);
        formData.append('entityID', entityID.toString());
        formData.append('filePurpose', filePurpose);

        return this.httpClient.post(
            this.baseURL + 'UploadFile',
            formData
        );
    }

    // ==========================================
    // FILE DOWNLOAD
    // ==========================================

    downloadFile(
        filePurpose: string,
        fileName: string
    ): Observable<Blob> {

        const params = new HttpParams()
            .set('filePurpose', filePurpose)
            .set('fileName', fileName);

        return this.httpClient.get(
            this.baseURL + 'DownloadFile',
            {
                params: params,
                responseType: 'blob'
            }
        );
    }

    // ==========================================
    // FOREIGN KEY DATA
    // ==========================================

    getForeignKeyData(
        tableName: string,
        keyColumn: string,
        nameColumns: string,
        filter: string
    ): Observable<any[]> {

        const params = new HttpParams()
            .set('tableName', tableName)
            .set('keyColumn', keyColumn)
            .set('nameColumns', nameColumns)
            .set('filter', filter);

        return this.httpClient.get<any[]>(
            this.baseURL + 'FetchForeignKeyData',
            { params: params }
        );
    }

    // ==========================================
    // COMMON MAPPING DATA
    // ==========================================

    getCommonMappingKeyData(
        tableName: string,
        keyColumn: string,
        nameColumns: string,
        filter: string
    ): Observable<any[]> {

        const params = new HttpParams()
            .set('tableName', tableName)
            .set('keyColumn', keyColumn)
            .set('nameColumns', nameColumns)
            .set('filter', filter);

        return this.httpClient.get<any[]>(
            this.baseURL + 'CommonMappingKeyData',
            { params: params }
        );
    }

    // ==========================================
    // QR CODE URL
    // ==========================================

    getQRCode(
        entityType: string,
        entityName: string,
        entityID: string
    ): string {

        const componentType =
            entityType === 'Block'
                ? 'customerselfpurchase/' + entityID
                : 'ViewDetails/' + entityType + '/' +
                entityName + '/' + entityID;

        return this.baseURL + componentType;
    }

}
