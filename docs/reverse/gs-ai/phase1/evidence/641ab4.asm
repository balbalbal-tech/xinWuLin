
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000641ab4:
  641ab4:	55                   	push   rbp
  641ab5:	48 89 e5             	mov    rbp,rsp
  641ab8:	53                   	push   rbx
  641ab9:	48 83 ec 68          	sub    rsp,0x68
  641abd:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  641ac1:	48 89 75 b0          	mov    QWORD PTR [rbp-0x50],rsi
  641ac5:	89 55 ac             	mov    DWORD PTR [rbp-0x54],edx
  641ac8:	89 4d a8             	mov    DWORD PTR [rbp-0x58],ecx
  641acb:	44 89 45 a4          	mov    DWORD PTR [rbp-0x5c],r8d
  641acf:	44 89 4d a0          	mov    DWORD PTR [rbp-0x60],r9d
  641ad3:	48 8b 05 8e c4 84 01 	mov    rax,QWORD PTR [rip+0x184c48e]        # 1e8df68
  641ada:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  641add:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  641ae1:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  641ae4:	48 98                	cdqe
  641ae6:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  641aed:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  641af1:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  641af5:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  641af9:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  641afd:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  641b01:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  641b04:	48 98                	cdqe
  641b06:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  641b0d:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  641b11:	4c 8d 40 08          	lea    r8,[rax+0x8]
  641b15:	48 8d 7d c8          	lea    rdi,[rbp-0x38]
  641b19:	8b 4d a8             	mov    ecx,DWORD PTR [rbp-0x58]
  641b1c:	8b 55 ac             	mov    edx,DWORD PTR [rbp-0x54]
  641b1f:	48 8b 5d b0          	mov    rbx,QWORD PTR [rbp-0x50]
  641b23:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  641b27:	8b 75 a0             	mov    esi,DWORD PTR [rbp-0x60]
  641b2a:	89 74 24 08          	mov    DWORD PTR [rsp+0x8],esi
  641b2e:	8b 75 a4             	mov    esi,DWORD PTR [rbp-0x5c]
  641b31:	89 34 24             	mov    DWORD PTR [rsp],esi
  641b34:	49 89 f9             	mov    r9,rdi
  641b37:	48 89 de             	mov    rsi,rbx
  641b3a:	48 89 c7             	mov    rdi,rax
  641b3d:	e8 bc 07 00 00       	call   6422fe
  641b42:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  641b46:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  641b4d:	e9 c5 00 00 00       	jmp    641c17
  641b52:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  641b56:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  641b5a:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  641b5e:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  641b61:	48 98                	cdqe
  641b63:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  641b6a:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  641b6e:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  641b71:	48 63 d2             	movsxd rdx,edx
  641b74:	48 83 c2 48          	add    rdx,0x48
  641b78:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  641b7c:	85 c0                	test   eax,eax
  641b7e:	0f 88 8e 00 00 00    	js     641c12
  641b84:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  641b88:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  641b8c:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  641b90:	48 8b 48 18          	mov    rcx,QWORD PTR [rax+0x18]
  641b94:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  641b98:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  641b9b:	48 98                	cdqe
  641b9d:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  641ba4:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  641ba8:	8b 4d ec             	mov    ecx,DWORD PTR [rbp-0x14]
  641bab:	48 63 c9             	movsxd rcx,ecx
  641bae:	48 83 c1 48          	add    rcx,0x48
  641bb2:	8b 44 88 08          	mov    eax,DWORD PTR [rax+rcx*4+0x8]
  641bb6:	48 98                	cdqe
  641bb8:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  641bbf:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  641bc3:	4c 8d 40 08          	lea    r8,[rax+0x8]
  641bc7:	48 8d 7d cc          	lea    rdi,[rbp-0x34]
  641bcb:	8b 4d a8             	mov    ecx,DWORD PTR [rbp-0x58]
  641bce:	8b 55 ac             	mov    edx,DWORD PTR [rbp-0x54]
  641bd1:	48 8b 5d b0          	mov    rbx,QWORD PTR [rbp-0x50]
  641bd5:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  641bd9:	8b 75 a0             	mov    esi,DWORD PTR [rbp-0x60]
  641bdc:	89 74 24 08          	mov    DWORD PTR [rsp+0x8],esi
  641be0:	8b 75 a4             	mov    esi,DWORD PTR [rbp-0x5c]
  641be3:	89 34 24             	mov    DWORD PTR [rsp],esi
  641be6:	49 89 f9             	mov    r9,rdi
  641be9:	48 89 de             	mov    rsi,rbx
  641bec:	48 89 c7             	mov    rdi,rax
  641bef:	e8 0a 07 00 00       	call   6422fe
  641bf4:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  641bf8:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  641bfb:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  641bfe:	39 c2                	cmp    edx,eax
  641c00:	7d 11                	jge    641c13
  641c02:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  641c05:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  641c08:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  641c0c:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  641c10:	eb 01                	jmp    641c13
  641c12:	90                   	nop
  641c13:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  641c17:	83 7d ec 07          	cmp    DWORD PTR [rbp-0x14],0x7
  641c1b:	0f 9e c0             	setle  al
  641c1e:	84 c0                	test   al,al
  641c20:	0f 85 2c ff ff ff    	jne    641b52
  641c26:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  641c2a:	48 83 c4 68          	add    rsp,0x68
  641c2e:	5b                   	pop    rbx
  641c2f:	c9                   	leave
  641c30:	c3                   	ret
