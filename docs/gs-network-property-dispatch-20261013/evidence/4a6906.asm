
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004a6906 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0xcca>:
  4a6906:	55                   	push   rbp
  4a6907:	48 89 e5             	mov    rbp,rsp
  4a690a:	53                   	push   rbx
  4a690b:	48 83 ec 48          	sub    rsp,0x48
  4a690f:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  4a6913:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  4a6917:	89 55 bc             	mov    DWORD PTR [rbp-0x44],edx
  4a691a:	48 89 4d b0          	mov    QWORD PTR [rbp-0x50],rcx
  4a691e:	c7 45 d0 00 00 00 00 	mov    DWORD PTR [rbp-0x30],0x0
  4a6925:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  4a692c:	c7 45 d8 08 00 00 80 	mov    DWORD PTR [rbp-0x28],0x80000008
  4a6933:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  4a693a:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  4a6941:	00 
  4a6942:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  4a6947:	0f 84 40 02 00 00    	je     4a6b8d <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0xf51>
  4a694d:	83 7d bc 00          	cmp    DWORD PTR [rbp-0x44],0x0
  4a6951:	0f 84 36 02 00 00    	je     4a6b8d <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0xf51>
  4a6957:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  4a695c:	0f 84 2b 02 00 00    	je     4a6b8d <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0xf51>
  4a6962:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4a6966:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4a696a:	48 85 c0             	test   rax,rax
  4a696d:	0f 85 d6 00 00 00    	jne    4a6a49 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0xe0d>
  4a6973:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4a6977:	8b 00                	mov    eax,DWORD PTR [rax]
  4a6979:	89 c7                	mov    edi,eax
  4a697b:	e8 c8 c4 ff ff       	call   4a2e48 <_ZN6KMutexD1Ev@@Base+0x4773c>
  4a6980:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  4a6984:	48 89 42 08          	mov    QWORD PTR [rdx+0x8],rax
  4a6988:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4a698c:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4a6990:	48 85 c0             	test   rax,rax
  4a6993:	0f 84 f4 01 00 00    	je     4a6b8d <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0xf51>
  4a6999:	c7 45 dc 01 00 00 00 	mov    DWORD PTR [rbp-0x24],0x1
  4a69a0:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4a69a4:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4a69a8:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a69ab:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a69ae:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  4a69b2:	48 83 c2 10          	add    rdx,0x10
  4a69b6:	48 8b 4d c8          	mov    rcx,QWORD PTR [rbp-0x38]
  4a69ba:	48 8b 49 08          	mov    rcx,QWORD PTR [rcx+0x8]
  4a69be:	48 8b 1d fb 31 9e 01 	mov    rbx,QWORD PTR [rip+0x19e31fb]        # 1e89bc0 <IID_IKG_Buffer_ReSize@@Base+0xb2cde0>
  4a69c5:	48 89 de             	mov    rsi,rbx
  4a69c8:	48 89 cf             	mov    rdi,rcx
  4a69cb:	ff d0                	call   rax
  4a69cd:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  4a69d0:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  4a69d4:	0f 88 b3 01 00 00    	js     4a6b8d <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0xf51>
  4a69da:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4a69de:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4a69e2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a69e5:	48 83 c0 18          	add    rax,0x18
  4a69e9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a69ec:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  4a69f0:	48 8b 52 08          	mov    rdx,QWORD PTR [rdx+0x8]
  4a69f4:	48 89 d7             	mov    rdi,rdx
  4a69f7:	ff d0                	call   rax
  4a69f9:	48 89 c2             	mov    rdx,rax
  4a69fc:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4a6a00:	48 89 50 18          	mov    QWORD PTR [rax+0x18],rdx
  4a6a04:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4a6a08:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  4a6a0c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4a6a10:	48 89 50 20          	mov    QWORD PTR [rax+0x20],rdx
  4a6a14:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4a6a18:	48 8b 58 18          	mov    rbx,QWORD PTR [rax+0x18]
  4a6a1c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4a6a20:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4a6a24:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a6a27:	48 83 c0 20          	add    rax,0x20
  4a6a2b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a6a2e:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  4a6a32:	48 8b 52 08          	mov    rdx,QWORD PTR [rdx+0x8]
  4a6a36:	48 89 d7             	mov    rdi,rdx
  4a6a39:	ff d0                	call   rax
  4a6a3b:	89 c0                	mov    eax,eax
  4a6a3d:	48 8d 14 03          	lea    rdx,[rbx+rax*1]
  4a6a41:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4a6a45:	48 89 50 28          	mov    QWORD PTR [rax+0x28],rdx
  4a6a49:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4a6a4d:	48 8b 50 20          	mov    rdx,QWORD PTR [rax+0x20]
  4a6a51:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  4a6a54:	48 01 c2             	add    rdx,rax
  4a6a57:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4a6a5b:	48 8b 40 28          	mov    rax,QWORD PTR [rax+0x28]
  4a6a5f:	48 39 c2             	cmp    rdx,rax
  4a6a62:	0f 86 eb 00 00 00    	jbe    4a6b53 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0xf17>
  4a6a68:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  4a6a6c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4a6a70:	48 89 d6             	mov    rsi,rdx
  4a6a73:	48 89 c7             	mov    rdi,rax
  4a6a76:	e8 f9 01 00 00       	call   4a6c74 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x1038>
  4a6a7b:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  4a6a7e:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  4a6a82:	0f 84 05 01 00 00    	je     4a6b8d <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0xf51>
  4a6a88:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4a6a8c:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  4a6a90:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  4a6a93:	48 01 c2             	add    rdx,rax
  4a6a96:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4a6a9a:	48 8b 40 28          	mov    rax,QWORD PTR [rax+0x28]
  4a6a9e:	48 39 c2             	cmp    rdx,rax
  4a6aa1:	0f 86 ac 00 00 00    	jbe    4a6b53 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0xf17>
  4a6aa7:	48 c7 45 e8 00 00 00 	mov    QWORD PTR [rbp-0x18],0x0
  4a6aae:	00 
  4a6aaf:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  4a6ab2:	89 c7                	mov    edi,eax
  4a6ab4:	e8 8f c3 ff ff       	call   4a2e48 <_ZN6KMutexD1Ev@@Base+0x4773c>
  4a6ab9:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  4a6abd:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  4a6ac2:	0f 84 c5 00 00 00    	je     4a6b8d <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0xf51>
  4a6ac8:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4a6acc:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a6acf:	48 83 c0 18          	add    rax,0x18
  4a6ad3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a6ad6:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  4a6ada:	48 89 d7             	mov    rdi,rdx
  4a6add:	ff d0                	call   rax
  4a6adf:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  4a6ae3:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  4a6ae8:	0f 84 9f 00 00 00    	je     4a6b8d <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0xf51>
  4a6aee:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  4a6af1:	48 8b 4d b0          	mov    rcx,QWORD PTR [rbp-0x50]
  4a6af5:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4a6af9:	48 89 ce             	mov    rsi,rcx
  4a6afc:	48 89 c7             	mov    rdi,rax
  4a6aff:	e8 c4 54 fa ff       	call   44bfc8 <memcpy@plt>
  4a6b04:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  4a6b08:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a6b0b:	48 83 c0 28          	add    rax,0x28
  4a6b0f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a6b12:	48 8b 4d e0          	mov    rcx,QWORD PTR [rbp-0x20]
  4a6b16:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  4a6b1a:	48 89 ce             	mov    rsi,rcx
  4a6b1d:	48 89 d7             	mov    rdi,rdx
  4a6b20:	ff d0                	call   rax
  4a6b22:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  4a6b25:	83 7d d4 01          	cmp    DWORD PTR [rbp-0x2c],0x1
  4a6b29:	75 62                	jne    4a6b8d <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0xf51>
  4a6b2b:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  4a6b30:	74 53                	je     4a6b85 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0xf49>
  4a6b32:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4a6b36:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a6b39:	48 83 c0 10          	add    rax,0x10
  4a6b3d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a6b40:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  4a6b44:	48 89 d7             	mov    rdi,rdx
  4a6b47:	ff d0                	call   rax
  4a6b49:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  4a6b50:	00 
  4a6b51:	eb 33                	jmp    4a6b86 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0xf4a>
  4a6b53:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  4a6b56:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4a6b5a:	48 8b 40 20          	mov    rax,QWORD PTR [rax+0x20]
  4a6b5e:	48 8b 4d b0          	mov    rcx,QWORD PTR [rbp-0x50]
  4a6b62:	48 89 ce             	mov    rsi,rcx
  4a6b65:	48 89 c7             	mov    rdi,rax
  4a6b68:	e8 5b 54 fa ff       	call   44bfc8 <memcpy@plt>
  4a6b6d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4a6b71:	48 8b 50 20          	mov    rdx,QWORD PTR [rax+0x20]
  4a6b75:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  4a6b78:	48 01 c2             	add    rdx,rax
  4a6b7b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4a6b7f:	48 89 50 20          	mov    QWORD PTR [rax+0x20],rdx
  4a6b83:	eb 01                	jmp    4a6b86 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0xf4a>
  4a6b85:	90                   	nop
  4a6b86:	c7 45 d0 01 00 00 00 	mov    DWORD PTR [rbp-0x30],0x1
  4a6b8d:	83 7d d0 00          	cmp    DWORD PTR [rbp-0x30],0x0
  4a6b91:	0f 85 d3 00 00 00    	jne    4a6c6a <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x102e>
  4a6b97:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  4a6b9c:	74 1f                	je     4a6bbd <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0xf81>
  4a6b9e:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4a6ba2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a6ba5:	48 83 c0 10          	add    rax,0x10
  4a6ba9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a6bac:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  4a6bb0:	48 89 d7             	mov    rdi,rdx
  4a6bb3:	ff d0                	call   rax
  4a6bb5:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  4a6bbc:	00 
  4a6bbd:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  4a6bc1:	0f 84 a3 00 00 00    	je     4a6c6a <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x102e>
  4a6bc7:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4a6bcb:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  4a6bcf:	48 85 c0             	test   rax,rax
  4a6bd2:	74 2b                	je     4a6bff <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0xfc3>
  4a6bd4:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4a6bd8:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  4a6bdc:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a6bdf:	48 83 c0 10          	add    rax,0x10
  4a6be3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a6be6:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  4a6bea:	48 8b 52 10          	mov    rdx,QWORD PTR [rdx+0x10]
  4a6bee:	48 89 d7             	mov    rdi,rdx
  4a6bf1:	ff d0                	call   rax
  4a6bf3:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4a6bf7:	48 c7 40 10 00 00 00 	mov    QWORD PTR [rax+0x10],0x0
  4a6bfe:	00 
  4a6bff:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4a6c03:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4a6c07:	48 85 c0             	test   rax,rax
  4a6c0a:	74 2b                	je     4a6c37 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0xffb>
  4a6c0c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4a6c10:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4a6c14:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a6c17:	48 83 c0 10          	add    rax,0x10
  4a6c1b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a6c1e:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  4a6c22:	48 8b 52 08          	mov    rdx,QWORD PTR [rdx+0x8]
  4a6c26:	48 89 d7             	mov    rdi,rdx
  4a6c29:	ff d0                	call   rax
  4a6c2b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4a6c2f:	48 c7 40 08 00 00 00 	mov    QWORD PTR [rax+0x8],0x0
  4a6c36:	00 
  4a6c37:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4a6c3b:	48 c7 40 28 00 00 00 	mov    QWORD PTR [rax+0x28],0x0
  4a6c42:	00 
  4a6c43:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4a6c47:	48 8b 50 28          	mov    rdx,QWORD PTR [rax+0x28]
  4a6c4b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4a6c4f:	48 89 50 20          	mov    QWORD PTR [rax+0x20],rdx
  4a6c53:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4a6c57:	48 8b 50 20          	mov    rdx,QWORD PTR [rax+0x20]
  4a6c5b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4a6c5f:	48 89 50 18          	mov    QWORD PTR [rax+0x18],rdx
  4a6c63:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  4a6c6a:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  4a6c6d:	48 83 c4 48          	add    rsp,0x48
  4a6c71:	5b                   	pop    rbx
  4a6c72:	c9                   	leave
  4a6c73:	c3                   	ret
