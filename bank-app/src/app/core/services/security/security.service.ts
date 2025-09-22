import { Injectable } from '@angular/core';
import { environment } from '../../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class SecurityService {

  private secretKey: string = environment.securitySecret;

  constructor() { }

  async encrypt(text: string): Promise<string> {
    const iv = crypto.getRandomValues(new Uint8Array(16)); // vector inicial
    const key = await this.getKey();
    const encoded = new TextEncoder().encode(text);

    const cipherBuffer = await crypto.subtle.encrypt(
      { name: 'AES-CBC', iv },
      key,
      encoded
    );

    // concatenamos IV + cipherText para poder enviarlo
    const combined = new Uint8Array(iv.length + cipherBuffer.byteLength);
    combined.set(iv);
    combined.set(new Uint8Array(cipherBuffer), iv.length);

    return btoa(String.fromCharCode(...combined)); // Base64
  }

  async decrypt(base64Cipher: string): Promise<string> {
    const combined = Uint8Array.from(atob(base64Cipher), c => c.charCodeAt(0));
    const iv = combined.slice(0, 16);
    const data = combined.slice(16);

    const key = await this.getKey();
    const plainBuffer = await crypto.subtle.decrypt(
      { name: 'AES-CBC', iv },
      key,
      data
    );

    return new TextDecoder().decode(plainBuffer);
  }
  
  private async getKey(): Promise<CryptoKey> {
    const enc = new TextEncoder();
    const keyBytes = enc.encode(this.secretKey.padEnd(32).substring(0, 32)); // 32 bytes para AES-256
    return crypto.subtle.importKey(
      'raw',
      keyBytes,
      { name: 'AES-CBC' },
      false,
      ['encrypt', 'decrypt']
    );
  }
}
