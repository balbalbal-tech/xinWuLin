
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000f668a8:
  f668a8:	55                   	push   rbp
  f668a9:	48 89 e5             	mov    rbp,rsp
  f668ac:	48 81 ec a0 00 00 00 	sub    rsp,0xa0
  f668b3:	48 89 7d 88          	mov    QWORD PTR [rbp-0x78],rdi
  f668b7:	48 89 75 80          	mov    QWORD PTR [rbp-0x80],rsi
  f668bb:	89 95 7c ff ff ff    	mov    DWORD PTR [rbp-0x84],edx
  f668c1:	48 89 8d 70 ff ff ff 	mov    QWORD PTR [rbp-0x90],rcx
  f668c8:	4c 89 85 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],r8
  f668cf:	48 c7 45 a8 00 00 00 	mov    QWORD PTR [rbp-0x58],0x0
  f668d6:	00 
  f668d7:	48 c7 45 b0 00 00 00 	mov    QWORD PTR [rbp-0x50],0x0
  f668de:	00 
  f668df:	c7 45 c0 00 00 00 00 	mov    DWORD PTR [rbp-0x40],0x0
  f668e6:	c7 45 c4 00 00 00 00 	mov    DWORD PTR [rbp-0x3c],0x0
  f668ed:	48 c7 45 c8 00 00 00 	mov    QWORD PTR [rbp-0x38],0x0
  f668f4:	00 
  f668f5:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f668f9:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  f668fc:	85 c0                	test   eax,eax
  f668fe:	74 10                	je     f66910
  f66900:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f66904:	48 8b 80 10 01 00 00 	mov    rax,QWORD PTR [rax+0x110]
  f6690b:	48 85 c0             	test   rax,rax
  f6690e:	75 22                	jne    f66932
  f66910:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f66914:	48 8d 35 75 5e 61 00 	lea    rsi,[rip+0x615e75]        # 157c790
  f6691b:	48 89 c7             	mov    rdi,rax
  f6691e:	b8 00 00 00 00       	mov    eax,0x0
  f66923:	e8 08 0f 00 00       	call   f67830
  f66928:	b8 00 00 00 00       	mov    eax,0x0
  f6692d:	e9 04 0a 00 00       	jmp    f67336
  f66932:	48 8b 55 80          	mov    rdx,QWORD PTR [rbp-0x80]
  f66936:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f6693a:	48 89 d6             	mov    rsi,rdx
  f6693d:	48 89 c7             	mov    rdi,rax
  f66940:	e8 d3 12 00 00       	call   f67c18
  f66945:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f66949:	48 8d 35 8a 5e 61 00 	lea    rsi,[rip+0x615e8a]        # 157c7da
  f66950:	48 89 c7             	mov    rdi,rax
  f66953:	e8 52 11 00 00       	call   f67aaa
  f66958:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f6695c:	48 8d 50 0c          	lea    rdx,[rax+0xc]
  f66960:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f66964:	48 89 d6             	mov    rsi,rdx
  f66967:	48 89 c7             	mov    rdi,rax
  f6696a:	e8 a9 12 00 00       	call   f67c18
  f6696f:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f66973:	48 8d 35 73 5e 61 00 	lea    rsi,[rip+0x615e73]        # 157c7ed
  f6697a:	48 89 c7             	mov    rdi,rax
  f6697d:	e8 28 11 00 00       	call   f67aaa
  f66982:	48 8b 55 80          	mov    rdx,QWORD PTR [rbp-0x80]
  f66986:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f6698a:	48 89 d6             	mov    rsi,rdx
  f6698d:	48 89 c7             	mov    rdi,rax
  f66990:	e8 93 11 00 00       	call   f67b28
  f66995:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f66999:	48 8b 80 10 01 00 00 	mov    rax,QWORD PTR [rax+0x110]
  f669a0:	be ff ff ff ff       	mov    esi,0xffffffff
  f669a5:	48 89 c7             	mov    rdi,rax
  f669a8:	e8 2c ea 01 00       	call   f853d9
  f669ad:	83 f8 05             	cmp    eax,0x5
  f669b0:	0f 95 c0             	setne  al
  f669b3:	84 c0                	test   al,al
  f669b5:	74 0a                	je     f669c1
  f669b7:	b8 00 00 00 00       	mov    eax,0x0
  f669bc:	e9 75 09 00 00       	jmp    f67336
  f669c1:	c7 45 d8 00 00 00 00 	mov    DWORD PTR [rbp-0x28],0x0
  f669c8:	e9 b4 08 00 00       	jmp    f67281
  f669cd:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  f669d0:	48 98                	cdqe
  f669d2:	48 03 85 70 ff ff ff 	add    rax,QWORD PTR [rbp-0x90]
  f669d9:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f669dc:	0f be c0             	movsx  eax,al
  f669df:	83 e8 4e             	sub    eax,0x4e
  f669e2:	83 f8 28             	cmp    eax,0x28
  f669e5:	0f 87 92 08 00 00    	ja     f6727d
  f669eb:	89 c0                	mov    eax,eax
  f669ed:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  f669f4:	00 
  f669f5:	48 8d 05 b0 5f 61 00 	lea    rax,[rip+0x615fb0]        # 157c9ac
  f669fc:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  f669ff:	48 63 d0             	movsxd rdx,eax
  f66a02:	48 8d 05 a3 5f 61 00 	lea    rax,[rip+0x615fa3]        # 157c9ac
  f66a09:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  f66a0d:	ff e0                	jmp    rax
  f66a0f:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f66a16:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  f66a19:	3d af 00 00 00       	cmp    eax,0xaf
  f66a1e:	77 34                	ja     f66a54
  f66a20:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f66a27:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
  f66a2b:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f66a32:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  f66a35:	89 c0                	mov    eax,eax
  f66a37:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  f66a3b:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  f66a42:	8b 52 04             	mov    edx,DWORD PTR [rdx+0x4]
  f66a45:	8d 4a 10             	lea    ecx,[rdx+0x10]
  f66a48:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  f66a4f:	89 4a 04             	mov    DWORD PTR [rdx+0x4],ecx
  f66a52:	eb 1d                	jmp    f66a71
  f66a54:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f66a5b:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  f66a5f:	48 89 d0             	mov    rax,rdx
  f66a62:	48 8d 4a 08          	lea    rcx,[rdx+0x8]
  f66a66:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  f66a6d:	48 89 4a 08          	mov    QWORD PTR [rdx+0x8],rcx
  f66a71:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f66a74:	48 89 45 a0          	mov    QWORD PTR [rbp-0x60],rax
  f66a78:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f66a7c:	48 8b 80 10 01 00 00 	mov    rax,QWORD PTR [rax+0x110]
  f66a83:	f2 0f 10 45 a0       	movsd  xmm0,QWORD PTR [rbp-0x60]
  f66a88:	48 89 c7             	mov    rdi,rax
  f66a8b:	e8 74 ef 01 00       	call   f85a04
  f66a90:	83 45 c0 01          	add    DWORD PTR [rbp-0x40],0x1
  f66a94:	e9 e4 07 00 00       	jmp    f6727d
  f66a99:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f66aa0:	8b 00                	mov    eax,DWORD PTR [rax]
  f66aa2:	83 f8 2f             	cmp    eax,0x2f
  f66aa5:	77 31                	ja     f66ad8
  f66aa7:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f66aae:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
  f66ab2:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f66ab9:	8b 00                	mov    eax,DWORD PTR [rax]
  f66abb:	89 c0                	mov    eax,eax
  f66abd:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  f66ac1:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  f66ac8:	8b 12                	mov    edx,DWORD PTR [rdx]
  f66aca:	8d 4a 08             	lea    ecx,[rdx+0x8]
  f66acd:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  f66ad4:	89 0a                	mov    DWORD PTR [rdx],ecx
  f66ad6:	eb 1d                	jmp    f66af5
  f66ad8:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f66adf:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  f66ae3:	48 89 d0             	mov    rax,rdx
  f66ae6:	48 8d 4a 08          	lea    rcx,[rdx+0x8]
  f66aea:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  f66af1:	48 89 4a 08          	mov    QWORD PTR [rdx+0x8],rcx
  f66af5:	8b 00                	mov    eax,DWORD PTR [rax]
  f66af7:	f2 0f 2a c0          	cvtsi2sd xmm0,eax
  f66afb:	f2 0f 11 45 a0       	movsd  QWORD PTR [rbp-0x60],xmm0
  f66b00:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f66b04:	48 8b 80 10 01 00 00 	mov    rax,QWORD PTR [rax+0x110]
  f66b0b:	f2 0f 10 45 a0       	movsd  xmm0,QWORD PTR [rbp-0x60]
  f66b10:	48 89 c7             	mov    rdi,rax
  f66b13:	e8 ec ee 01 00       	call   f85a04
  f66b18:	83 45 c0 01          	add    DWORD PTR [rbp-0x40],0x1
  f66b1c:	e9 5c 07 00 00       	jmp    f6727d
  f66b21:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f66b28:	8b 00                	mov    eax,DWORD PTR [rax]
  f66b2a:	83 f8 2f             	cmp    eax,0x2f
  f66b2d:	77 31                	ja     f66b60
  f66b2f:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f66b36:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
  f66b3a:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f66b41:	8b 00                	mov    eax,DWORD PTR [rax]
  f66b43:	89 c0                	mov    eax,eax
  f66b45:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  f66b49:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  f66b50:	8b 12                	mov    edx,DWORD PTR [rdx]
  f66b52:	8d 4a 08             	lea    ecx,[rdx+0x8]
  f66b55:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  f66b5c:	89 0a                	mov    DWORD PTR [rdx],ecx
  f66b5e:	eb 1d                	jmp    f66b7d
  f66b60:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f66b67:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  f66b6b:	48 89 d0             	mov    rax,rdx
  f66b6e:	48 8d 4a 08          	lea    rcx,[rdx+0x8]
  f66b72:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  f66b79:	48 89 4a 08          	mov    QWORD PTR [rdx+0x8],rcx
  f66b7d:	8b 00                	mov    eax,DWORD PTR [rax]
  f66b7f:	89 c0                	mov    eax,eax
  f66b81:	48 85 c0             	test   rax,rax
  f66b84:	78 07                	js     f66b8d
  f66b86:	f2 48 0f 2a c0       	cvtsi2sd xmm0,rax
  f66b8b:	eb 15                	jmp    f66ba2
  f66b8d:	48 89 c2             	mov    rdx,rax
  f66b90:	48 d1 ea             	shr    rdx,1
  f66b93:	83 e0 01             	and    eax,0x1
  f66b96:	48 09 c2             	or     rdx,rax
  f66b99:	f2 48 0f 2a c2       	cvtsi2sd xmm0,rdx
  f66b9e:	f2 0f 58 c0          	addsd  xmm0,xmm0
  f66ba2:	f2 0f 11 45 a0       	movsd  QWORD PTR [rbp-0x60],xmm0
  f66ba7:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f66bab:	48 8b 80 10 01 00 00 	mov    rax,QWORD PTR [rax+0x110]
  f66bb2:	f2 0f 10 45 a0       	movsd  xmm0,QWORD PTR [rbp-0x60]
  f66bb7:	48 89 c7             	mov    rdi,rax
  f66bba:	e8 45 ee 01 00       	call   f85a04
  f66bbf:	83 45 c0 01          	add    DWORD PTR [rbp-0x40],0x1
  f66bc3:	e9 b5 06 00 00       	jmp    f6727d
  f66bc8:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f66bcf:	8b 00                	mov    eax,DWORD PTR [rax]
  f66bd1:	83 f8 2f             	cmp    eax,0x2f
  f66bd4:	77 31                	ja     f66c07
  f66bd6:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f66bdd:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
  f66be1:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f66be8:	8b 00                	mov    eax,DWORD PTR [rax]
  f66bea:	89 c0                	mov    eax,eax
  f66bec:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  f66bf0:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  f66bf7:	8b 12                	mov    edx,DWORD PTR [rdx]
  f66bf9:	8d 4a 08             	lea    ecx,[rdx+0x8]
  f66bfc:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  f66c03:	89 0a                	mov    DWORD PTR [rdx],ecx
  f66c05:	eb 1d                	jmp    f66c24
  f66c07:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f66c0e:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  f66c12:	48 89 d0             	mov    rax,rdx
  f66c15:	48 8d 4a 08          	lea    rcx,[rdx+0x8]
  f66c19:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  f66c20:	48 89 4a 08          	mov    QWORD PTR [rdx+0x8],rcx
  f66c24:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f66c27:	48 89 45 a8          	mov    QWORD PTR [rbp-0x58],rax
  f66c2b:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f66c2f:	48 8b 80 10 01 00 00 	mov    rax,QWORD PTR [rax+0x110]
  f66c36:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  f66c3a:	48 89 d6             	mov    rsi,rdx
  f66c3d:	48 89 c7             	mov    rdi,rax
  f66c40:	e8 a7 ee 01 00       	call   f85aec
  f66c45:	83 45 c0 01          	add    DWORD PTR [rbp-0x40],0x1
  f66c49:	e9 2f 06 00 00       	jmp    f6727d
  f66c4e:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f66c52:	48 8b 80 10 01 00 00 	mov    rax,QWORD PTR [rax+0x110]
  f66c59:	48 89 c7             	mov    rdi,rax
  f66c5c:	e8 51 ed 01 00       	call   f859b2
  f66c61:	83 45 c0 01          	add    DWORD PTR [rbp-0x40],0x1
  f66c65:	e9 13 06 00 00       	jmp    f6727d
  f66c6a:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f66c71:	8b 00                	mov    eax,DWORD PTR [rax]
  f66c73:	83 f8 2f             	cmp    eax,0x2f
  f66c76:	77 31                	ja     f66ca9
  f66c78:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f66c7f:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
  f66c83:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f66c8a:	8b 00                	mov    eax,DWORD PTR [rax]
  f66c8c:	89 c0                	mov    eax,eax
  f66c8e:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  f66c92:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  f66c99:	8b 12                	mov    edx,DWORD PTR [rdx]
  f66c9b:	8d 4a 08             	lea    ecx,[rdx+0x8]
  f66c9e:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  f66ca5:	89 0a                	mov    DWORD PTR [rdx],ecx
  f66ca7:	eb 1d                	jmp    f66cc6
  f66ca9:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f66cb0:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  f66cb4:	48 89 d0             	mov    rax,rdx
  f66cb7:	48 8d 4a 08          	lea    rcx,[rdx+0x8]
  f66cbb:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  f66cc2:	48 89 4a 08          	mov    QWORD PTR [rdx+0x8],rcx
  f66cc6:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f66cc9:	48 89 45 b8          	mov    QWORD PTR [rbp-0x48],rax
  f66ccd:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f66cd1:	48 8b 80 10 01 00 00 	mov    rax,QWORD PTR [rax+0x110]
  f66cd8:	48 8b 4d b8          	mov    rcx,QWORD PTR [rbp-0x48]
  f66cdc:	ba 00 00 00 00       	mov    edx,0x0
  f66ce1:	48 89 ce             	mov    rsi,rcx
  f66ce4:	48 89 c7             	mov    rdi,rax
  f66ce7:	e8 49 ee 01 00       	call   f85b35
  f66cec:	83 45 c0 01          	add    DWORD PTR [rbp-0x40],0x1
  f66cf0:	e9 88 05 00 00       	jmp    f6727d
  f66cf5:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f66cfc:	8b 00                	mov    eax,DWORD PTR [rax]
  f66cfe:	83 f8 2f             	cmp    eax,0x2f
  f66d01:	77 31                	ja     f66d34
  f66d03:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f66d0a:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
  f66d0e:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f66d15:	8b 00                	mov    eax,DWORD PTR [rax]
  f66d17:	89 c0                	mov    eax,eax
  f66d19:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  f66d1d:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  f66d24:	8b 12                	mov    edx,DWORD PTR [rdx]
  f66d26:	8d 4a 08             	lea    ecx,[rdx+0x8]
  f66d29:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  f66d30:	89 0a                	mov    DWORD PTR [rdx],ecx
  f66d32:	eb 1d                	jmp    f66d51
  f66d34:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f66d3b:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  f66d3f:	48 89 d0             	mov    rax,rdx
  f66d42:	48 8d 4a 08          	lea    rcx,[rdx+0x8]
  f66d46:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  f66d4d:	48 89 4a 08          	mov    QWORD PTR [rdx+0x8],rcx
  f66d51:	8b 00                	mov    eax,DWORD PTR [rax]
  f66d53:	f2 0f 2a c0          	cvtsi2sd xmm0,eax
  f66d57:	f2 0f 11 45 a0       	movsd  QWORD PTR [rbp-0x60],xmm0
  f66d5c:	f2 0f 10 45 a0       	movsd  xmm0,QWORD PTR [rbp-0x60]
  f66d61:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  f66d65:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  f66d68:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f66d6c:	48 8b 80 10 01 00 00 	mov    rax,QWORD PTR [rax+0x110]
  f66d73:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  f66d76:	89 d6                	mov    esi,edx
  f66d78:	48 89 c7             	mov    rdi,rax
  f66d7b:	e8 e5 e5 01 00       	call   f85365
  f66d80:	83 45 c0 01          	add    DWORD PTR [rbp-0x40],0x1
  f66d84:	e9 f4 04 00 00       	jmp    f6727d
  f66d89:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  f66d8c:	48 98                	cdqe
  f66d8e:	48 83 c0 01          	add    rax,0x1
  f66d92:	48 03 85 70 ff ff ff 	add    rax,QWORD PTR [rbp-0x90]
  f66d99:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f66d9c:	0f be c0             	movsx  eax,al
  f66d9f:	83 f8 32             	cmp    eax,0x32
  f66da2:	0f 84 2b 01 00 00    	je     f66ed3
  f66da8:	83 f8 32             	cmp    eax,0x32
  f66dab:	7f 0a                	jg     f66db7
  f66dad:	83 f8 31             	cmp    eax,0x31
  f66db0:	74 1c                	je     f66dce
  f66db2:	e9 c6 04 00 00       	jmp    f6727d
  f66db7:	83 f8 33             	cmp    eax,0x33
  f66dba:	0f 84 1a 02 00 00    	je     f66fda
  f66dc0:	83 f8 34             	cmp    eax,0x34
  f66dc3:	0f 84 18 03 00 00    	je     f670e1
  f66dc9:	e9 af 04 00 00       	jmp    f6727d
  f66dce:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f66dd5:	8b 00                	mov    eax,DWORD PTR [rax]
  f66dd7:	83 f8 2f             	cmp    eax,0x2f
  f66dda:	77 31                	ja     f66e0d
  f66ddc:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f66de3:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
  f66de7:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f66dee:	8b 00                	mov    eax,DWORD PTR [rax]
  f66df0:	89 c0                	mov    eax,eax
  f66df2:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  f66df6:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  f66dfd:	8b 12                	mov    edx,DWORD PTR [rdx]
  f66dff:	8d 4a 08             	lea    ecx,[rdx+0x8]
  f66e02:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  f66e09:	89 0a                	mov    DWORD PTR [rdx],ecx
  f66e0b:	eb 1d                	jmp    f66e2a
  f66e0d:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f66e14:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  f66e18:	48 89 d0             	mov    rax,rdx
  f66e1b:	48 8d 4a 08          	lea    rcx,[rdx+0x8]
  f66e1f:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  f66e26:	48 89 4a 08          	mov    QWORD PTR [rdx+0x8],rcx
  f66e2a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f66e2d:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  f66e31:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  f66e36:	75 0a                	jne    f66e42
  f66e38:	b8 00 00 00 00       	mov    eax,0x0
  f66e3d:	e9 f4 04 00 00       	jmp    f67336
  f66e42:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f66e46:	48 8b 80 10 01 00 00 	mov    rax,QWORD PTR [rax+0x110]
  f66e4d:	48 89 c7             	mov    rdi,rax
  f66e50:	e8 5a f3 01 00       	call   f861af
  f66e55:	48 c7 45 c8 00 00 00 	mov    QWORD PTR [rbp-0x38],0x0
  f66e5c:	00 
  f66e5d:	eb 50                	jmp    f66eaf
  f66e5f:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  f66e63:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f66e67:	48 89 d6             	mov    rsi,rdx
  f66e6a:	48 89 c7             	mov    rdi,rax
  f66e6d:	e8 6a 19 00 00       	call   f687dc
  f66e72:	f2 0f 10 00          	movsd  xmm0,QWORD PTR [rax]
  f66e76:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f66e7a:	48 8b 80 10 01 00 00 	mov    rax,QWORD PTR [rax+0x110]
  f66e81:	48 89 c7             	mov    rdi,rax
  f66e84:	e8 7b eb 01 00       	call   f85a04
  f66e89:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f66e8d:	83 c0 01             	add    eax,0x1
  f66e90:	89 c2                	mov    edx,eax
  f66e92:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f66e96:	48 8b 80 10 01 00 00 	mov    rax,QWORD PTR [rax+0x110]
  f66e9d:	be fe ff ff ff       	mov    esi,0xfffffffe
  f66ea2:	48 89 c7             	mov    rdi,rax
  f66ea5:	e8 e0 f4 01 00       	call   f8638a
  f66eaa:	48 83 45 c8 01       	add    QWORD PTR [rbp-0x38],0x1
  f66eaf:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f66eb3:	48 89 c7             	mov    rdi,rax
  f66eb6:	e8 f7 18 00 00       	call   f687b2
  f66ebb:	48 3b 45 c8          	cmp    rax,QWORD PTR [rbp-0x38]
  f66ebf:	0f 97 c0             	seta   al
  f66ec2:	84 c0                	test   al,al
  f66ec4:	75 99                	jne    f66e5f
  f66ec6:	83 45 d8 01          	add    DWORD PTR [rbp-0x28],0x1
  f66eca:	83 45 c0 01          	add    DWORD PTR [rbp-0x40],0x1
  f66ece:	e9 1a 03 00 00       	jmp    f671ed
  f66ed3:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f66eda:	8b 00                	mov    eax,DWORD PTR [rax]
  f66edc:	83 f8 2f             	cmp    eax,0x2f
  f66edf:	77 31                	ja     f66f12
  f66ee1:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f66ee8:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
  f66eec:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f66ef3:	8b 00                	mov    eax,DWORD PTR [rax]
  f66ef5:	89 c0                	mov    eax,eax
  f66ef7:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  f66efb:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  f66f02:	8b 12                	mov    edx,DWORD PTR [rdx]
  f66f04:	8d 4a 08             	lea    ecx,[rdx+0x8]
  f66f07:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  f66f0e:	89 0a                	mov    DWORD PTR [rdx],ecx
  f66f10:	eb 1d                	jmp    f66f2f
  f66f12:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f66f19:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  f66f1d:	48 89 d0             	mov    rax,rdx
  f66f20:	48 8d 4a 08          	lea    rcx,[rdx+0x8]
  f66f24:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  f66f2b:	48 89 4a 08          	mov    QWORD PTR [rdx+0x8],rcx
  f66f2f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f66f32:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f66f36:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  f66f3b:	75 0a                	jne    f66f47
  f66f3d:	b8 00 00 00 00       	mov    eax,0x0
  f66f42:	e9 ef 03 00 00       	jmp    f67336
  f66f47:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f66f4b:	48 8b 80 10 01 00 00 	mov    rax,QWORD PTR [rax+0x110]
  f66f52:	48 89 c7             	mov    rdi,rax
  f66f55:	e8 55 f2 01 00       	call   f861af
  f66f5a:	48 c7 45 c8 00 00 00 	mov    QWORD PTR [rbp-0x38],0x0
  f66f61:	00 
  f66f62:	eb 52                	jmp    f66fb6
  f66f64:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  f66f68:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f66f6c:	48 89 d6             	mov    rsi,rdx
  f66f6f:	48 89 c7             	mov    rdi,rax
  f66f72:	e8 6b de 56 ff       	call   4d4de2
  f66f77:	8b 00                	mov    eax,DWORD PTR [rax]
  f66f79:	f2 0f 2a c0          	cvtsi2sd xmm0,eax
  f66f7d:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f66f81:	48 8b 80 10 01 00 00 	mov    rax,QWORD PTR [rax+0x110]
  f66f88:	48 89 c7             	mov    rdi,rax
  f66f8b:	e8 74 ea 01 00       	call   f85a04
  f66f90:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f66f94:	83 c0 01             	add    eax,0x1
  f66f97:	89 c2                	mov    edx,eax
  f66f99:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f66f9d:	48 8b 80 10 01 00 00 	mov    rax,QWORD PTR [rax+0x110]
  f66fa4:	be fe ff ff ff       	mov    esi,0xfffffffe
  f66fa9:	48 89 c7             	mov    rdi,rax
  f66fac:	e8 d9 f3 01 00       	call   f8638a
  f66fb1:	48 83 45 c8 01       	add    QWORD PTR [rbp-0x38],0x1
  f66fb6:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f66fba:	48 89 c7             	mov    rdi,rax
  f66fbd:	e8 f6 dd 56 ff       	call   4d4db8
  f66fc2:	48 3b 45 c8          	cmp    rax,QWORD PTR [rbp-0x38]
  f66fc6:	0f 97 c0             	seta   al
  f66fc9:	84 c0                	test   al,al
  f66fcb:	75 97                	jne    f66f64
  f66fcd:	83 45 d8 01          	add    DWORD PTR [rbp-0x28],0x1
  f66fd1:	83 45 c0 01          	add    DWORD PTR [rbp-0x40],0x1
  f66fd5:	e9 13 02 00 00       	jmp    f671ed
  f66fda:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f66fe1:	8b 00                	mov    eax,DWORD PTR [rax]
  f66fe3:	83 f8 2f             	cmp    eax,0x2f
  f66fe6:	77 31                	ja     f67019
  f66fe8:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f66fef:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
  f66ff3:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f66ffa:	8b 00                	mov    eax,DWORD PTR [rax]
  f66ffc:	89 c0                	mov    eax,eax
  f66ffe:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  f67002:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  f67009:	8b 12                	mov    edx,DWORD PTR [rdx]
  f6700b:	8d 4a 08             	lea    ecx,[rdx+0x8]
  f6700e:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  f67015:	89 0a                	mov    DWORD PTR [rdx],ecx
  f67017:	eb 1d                	jmp    f67036
  f67019:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f67020:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  f67024:	48 89 d0             	mov    rax,rdx
  f67027:	48 8d 4a 08          	lea    rcx,[rdx+0x8]
  f6702b:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  f67032:	48 89 4a 08          	mov    QWORD PTR [rdx+0x8],rcx
  f67036:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f67039:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f6703d:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  f67042:	75 0a                	jne    f6704e
  f67044:	b8 00 00 00 00       	mov    eax,0x0
  f67049:	e9 e8 02 00 00       	jmp    f67336
  f6704e:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f67052:	48 8b 80 10 01 00 00 	mov    rax,QWORD PTR [rax+0x110]
  f67059:	48 89 c7             	mov    rdi,rax
  f6705c:	e8 4e f1 01 00       	call   f861af
  f67061:	48 c7 45 c8 00 00 00 	mov    QWORD PTR [rbp-0x38],0x0
  f67068:	00 
  f67069:	eb 52                	jmp    f670bd
  f6706b:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  f6706f:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f67073:	48 89 d6             	mov    rsi,rdx
  f67076:	48 89 c7             	mov    rdi,rax
  f67079:	e8 a8 17 00 00       	call   f68826
  f6707e:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f67081:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f67085:	48 8b 80 10 01 00 00 	mov    rax,QWORD PTR [rax+0x110]
  f6708c:	48 89 d6             	mov    rsi,rdx
  f6708f:	48 89 c7             	mov    rdi,rax
  f67092:	e8 55 ea 01 00       	call   f85aec
  f67097:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f6709b:	83 c0 01             	add    eax,0x1
  f6709e:	89 c2                	mov    edx,eax
  f670a0:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f670a4:	48 8b 80 10 01 00 00 	mov    rax,QWORD PTR [rax+0x110]
  f670ab:	be fe ff ff ff       	mov    esi,0xfffffffe
  f670b0:	48 89 c7             	mov    rdi,rax
  f670b3:	e8 d2 f2 01 00       	call   f8638a
  f670b8:	48 83 45 c8 01       	add    QWORD PTR [rbp-0x38],0x1
  f670bd:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f670c1:	48 89 c7             	mov    rdi,rax
  f670c4:	e8 33 17 00 00       	call   f687fc
  f670c9:	48 3b 45 c8          	cmp    rax,QWORD PTR [rbp-0x38]
  f670cd:	0f 97 c0             	seta   al
  f670d0:	84 c0                	test   al,al
  f670d2:	75 97                	jne    f6706b
  f670d4:	83 45 d8 01          	add    DWORD PTR [rbp-0x28],0x1
  f670d8:	83 45 c0 01          	add    DWORD PTR [rbp-0x40],0x1
  f670dc:	e9 0c 01 00 00       	jmp    f671ed
  f670e1:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f670e8:	8b 00                	mov    eax,DWORD PTR [rax]
  f670ea:	83 f8 2f             	cmp    eax,0x2f
  f670ed:	77 31                	ja     f67120
  f670ef:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f670f6:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
  f670fa:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f67101:	8b 00                	mov    eax,DWORD PTR [rax]
  f67103:	89 c0                	mov    eax,eax
  f67105:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  f67109:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  f67110:	8b 12                	mov    edx,DWORD PTR [rdx]
  f67112:	8d 4a 08             	lea    ecx,[rdx+0x8]
  f67115:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  f6711c:	89 0a                	mov    DWORD PTR [rdx],ecx
  f6711e:	eb 1d                	jmp    f6713d
  f67120:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f67127:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  f6712b:	48 89 d0             	mov    rax,rdx
  f6712e:	48 8d 4a 08          	lea    rcx,[rdx+0x8]
  f67132:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  f67139:	48 89 4a 08          	mov    QWORD PTR [rdx+0x8],rcx
  f6713d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f67140:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f67144:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  f67149:	75 0a                	jne    f67155
  f6714b:	b8 00 00 00 00       	mov    eax,0x0
  f67150:	e9 e1 01 00 00       	jmp    f67336
  f67155:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f67159:	48 8b 80 10 01 00 00 	mov    rax,QWORD PTR [rax+0x110]
  f67160:	48 89 c7             	mov    rdi,rax
  f67163:	e8 47 f0 01 00       	call   f861af
  f67168:	48 c7 45 c8 00 00 00 	mov    QWORD PTR [rbp-0x38],0x0
  f6716f:	00 
  f67170:	eb 57                	jmp    f671c9
  f67172:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  f67176:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f6717a:	48 89 d6             	mov    rsi,rdx
  f6717d:	48 89 c7             	mov    rdi,rax
  f67180:	e8 eb 16 00 00       	call   f68870
  f67185:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  f67188:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f6718c:	48 8b 80 10 01 00 00 	mov    rax,QWORD PTR [rax+0x110]
  f67193:	ba 00 00 00 00       	mov    edx,0x0
  f67198:	48 89 ce             	mov    rsi,rcx
  f6719b:	48 89 c7             	mov    rdi,rax
  f6719e:	e8 92 e9 01 00       	call   f85b35
  f671a3:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f671a7:	83 c0 01             	add    eax,0x1
  f671aa:	89 c2                	mov    edx,eax
  f671ac:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f671b0:	48 8b 80 10 01 00 00 	mov    rax,QWORD PTR [rax+0x110]
  f671b7:	be fe ff ff ff       	mov    esi,0xfffffffe
  f671bc:	48 89 c7             	mov    rdi,rax
  f671bf:	e8 c6 f1 01 00       	call   f8638a
  f671c4:	48 83 45 c8 01       	add    QWORD PTR [rbp-0x38],0x1
  f671c9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f671cd:	48 89 c7             	mov    rdi,rax
  f671d0:	e8 71 16 00 00       	call   f68846
  f671d5:	48 3b 45 c8          	cmp    rax,QWORD PTR [rbp-0x38]
  f671d9:	0f 97 c0             	seta   al
  f671dc:	84 c0                	test   al,al
  f671de:	75 92                	jne    f67172
  f671e0:	83 45 d8 01          	add    DWORD PTR [rbp-0x28],0x1
  f671e4:	83 45 c0 01          	add    DWORD PTR [rbp-0x40],0x1
  f671e8:	e9 90 00 00 00       	jmp    f6727d
  f671ed:	e9 8b 00 00 00       	jmp    f6727d
  f671f2:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f671f9:	8b 00                	mov    eax,DWORD PTR [rax]
  f671fb:	83 f8 2f             	cmp    eax,0x2f
  f671fe:	77 31                	ja     f67231
  f67200:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f67207:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
  f6720b:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f67212:	8b 00                	mov    eax,DWORD PTR [rax]
  f67214:	89 c0                	mov    eax,eax
  f67216:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  f6721a:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  f67221:	8b 12                	mov    edx,DWORD PTR [rdx]
  f67223:	8d 4a 08             	lea    ecx,[rdx+0x8]
  f67226:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  f6722d:	89 0a                	mov    DWORD PTR [rdx],ecx
  f6722f:	eb 1d                	jmp    f6724e
  f67231:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f67238:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  f6723c:	48 89 d0             	mov    rax,rdx
  f6723f:	48 8d 4a 08          	lea    rcx,[rdx+0x8]
  f67243:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  f6724a:	48 89 4a 08          	mov    QWORD PTR [rdx+0x8],rcx
  f6724e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f67251:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  f67255:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f67259:	8b 90 0c 01 00 00    	mov    edx,DWORD PTR [rax+0x10c]
  f6725f:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f67263:	48 8b 80 10 01 00 00 	mov    rax,QWORD PTR [rax+0x110]
  f6726a:	48 8b 4d b0          	mov    rcx,QWORD PTR [rbp-0x50]
  f6726e:	48 89 ce             	mov    rsi,rcx
  f67271:	48 89 c7             	mov    rdi,rax
  f67274:	e8 e7 e8 01 00       	call   f85b60
  f67279:	83 45 c0 01          	add    DWORD PTR [rbp-0x40],0x1
  f6727d:	83 45 d8 01          	add    DWORD PTR [rbp-0x28],0x1
  f67281:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  f67284:	48 98                	cdqe
  f67286:	48 03 85 70 ff ff ff 	add    rax,QWORD PTR [rbp-0x90]
  f6728d:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f67290:	84 c0                	test   al,al
  f67292:	0f 95 c0             	setne  al
  f67295:	84 c0                	test   al,al
  f67297:	0f 85 30 f7 ff ff    	jne    f669cd
  f6729d:	c7 45 9c 00 00 00 00 	mov    DWORD PTR [rbp-0x64],0x0
  f672a4:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f672a8:	8b 88 18 01 00 00    	mov    ecx,DWORD PTR [rax+0x118]
  f672ae:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f672b2:	48 8b 80 10 01 00 00 	mov    rax,QWORD PTR [rax+0x110]
  f672b9:	48 8d 55 9c          	lea    rdx,[rbp-0x64]
  f672bd:	89 ce                	mov    esi,ecx
  f672bf:	48 89 c7             	mov    rdi,rax
  f672c2:	e8 1a fa 01 00       	call   f86ce1
  f672c7:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f672cb:	48 8b 80 10 01 00 00 	mov    rax,QWORD PTR [rax+0x110]
  f672d2:	8b 95 7c ff ff ff    	mov    edx,DWORD PTR [rbp-0x84]
  f672d8:	8b 4d c0             	mov    ecx,DWORD PTR [rbp-0x40]
  f672db:	89 ce                	mov    esi,ecx
  f672dd:	48 89 c7             	mov    rdi,rax
  f672e0:	e8 83 21 02 00       	call   f89468
  f672e5:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  f672e8:	8b 4d 9c             	mov    ecx,DWORD PTR [rbp-0x64]
  f672eb:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f672ef:	48 8b 80 10 01 00 00 	mov    rax,QWORD PTR [rax+0x110]
  f672f6:	ba 00 00 00 00       	mov    edx,0x0
  f672fb:	89 ce                	mov    esi,ecx
  f672fd:	48 89 c7             	mov    rdi,rax
  f67300:	e8 dc f9 01 00       	call   f86ce1
  f67305:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  f67309:	74 26                	je     f67331
  f6730b:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  f6730e:	48 8b 55 80          	mov    rdx,QWORD PTR [rbp-0x80]
  f67312:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f67316:	48 8d 35 63 56 61 00 	lea    rsi,[rip+0x615663]        # 157c980
  f6731d:	48 89 c7             	mov    rdi,rax
  f67320:	b8 00 00 00 00       	mov    eax,0x0
  f67325:	e8 06 05 00 00       	call   f67830
  f6732a:	b8 00 00 00 00       	mov    eax,0x0
  f6732f:	eb 05                	jmp    f67336
  f67331:	b8 01 00 00 00       	mov    eax,0x1
  f67336:	c9                   	leave
  f67337:	c3                   	ret
