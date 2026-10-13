
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000064eac0 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x3fa0>:
  64eac0:	55                   	push   rbp
  64eac1:	48 89 e5             	mov    rbp,rsp
  64eac4:	48 81 ec d0 00 00 00 	sub    rsp,0xd0
  64eacb:	48 89 bd 48 ff ff ff 	mov    QWORD PTR [rbp-0xb8],rdi
  64ead2:	89 b5 44 ff ff ff    	mov    DWORD PTR [rbp-0xbc],esi
  64ead8:	48 89 95 38 ff ff ff 	mov    QWORD PTR [rbp-0xc8],rdx
  64eadf:	48 89 8d 30 ff ff ff 	mov    QWORD PTR [rbp-0xd0],rcx
  64eae6:	48 8d 85 50 ff ff ff 	lea    rax,[rbp-0xb0]
  64eaed:	ba 80 00 00 00       	mov    edx,0x80
  64eaf2:	be 00 00 00 00       	mov    esi,0x0
  64eaf7:	48 89 c7             	mov    rdi,rax
  64eafa:	e8 69 c7 df ff       	call   44b268 <memset@plt>
  64eaff:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  64eb06:	48 89 c7             	mov    rdi,rax
  64eb09:	e8 ca c8 df ff       	call   44b3d8 <strlen@plt>
  64eb0e:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  64eb11:	48 8b 85 30 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd0]
  64eb18:	48 89 c7             	mov    rdi,rax
  64eb1b:	e8 b8 c8 df ff       	call   44b3d8 <strlen@plt>
  64eb20:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  64eb23:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  64eb26:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  64eb29:	8d 04 02             	lea    eax,[rdx+rax*1]
  64eb2c:	83 c0 0e             	add    eax,0xe
  64eb2f:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  64eb32:	48 8d 85 50 ff ff ff 	lea    rax,[rbp-0xb0]
  64eb39:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  64eb3d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64eb41:	48 83 c0 0a          	add    rax,0xa
  64eb45:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  64eb49:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  64eb50:	48 89 c7             	mov    rdi,rax
  64eb53:	e8 80 c8 df ff       	call   44b3d8 <strlen@plt>
  64eb58:	48 83 c0 02          	add    rax,0x2
  64eb5c:	48 03 45 f0          	add    rax,QWORD PTR [rbp-0x10]
  64eb60:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  64eb64:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64eb68:	c6 00 23             	mov    BYTE PTR [rax],0x23
  64eb6b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64eb6f:	c6 40 05 06          	mov    BYTE PTR [rax+0x5],0x6
  64eb73:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64eb77:	8b 95 44 ff ff ff    	mov    edx,DWORD PTR [rbp-0xbc]
  64eb7d:	89 50 06             	mov    DWORD PTR [rax+0x6],edx
  64eb80:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  64eb83:	83 e8 01             	sub    eax,0x1
  64eb86:	89 c2                	mov    edx,eax
  64eb88:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64eb8c:	89 50 01             	mov    DWORD PTR [rax+0x1],edx
  64eb8f:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  64eb96:	48 89 c7             	mov    rdi,rax
  64eb99:	e8 3a c8 df ff       	call   44b3d8 <strlen@plt>
  64eb9e:	89 c2                	mov    edx,eax
  64eba0:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  64eba4:	88 10                	mov    BYTE PTR [rax],dl
  64eba6:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  64ebaa:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  64ebad:	0f b6 c0             	movzx  eax,al
  64ebb0:	83 c0 01             	add    eax,0x1
  64ebb3:	48 63 d0             	movsxd rdx,eax
  64ebb6:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  64ebba:	48 8d 48 01          	lea    rcx,[rax+0x1]
  64ebbe:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  64ebc5:	48 89 c6             	mov    rsi,rax
  64ebc8:	48 89 cf             	mov    rdi,rcx
  64ebcb:	e8 f8 d3 df ff       	call   44bfc8 <memcpy@plt>
  64ebd0:	48 8b 85 30 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd0]
  64ebd7:	48 89 c7             	mov    rdi,rax
  64ebda:	e8 f9 c7 df ff       	call   44b3d8 <strlen@plt>
  64ebdf:	89 c2                	mov    edx,eax
  64ebe1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  64ebe5:	88 10                	mov    BYTE PTR [rax],dl
  64ebe7:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  64ebeb:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  64ebee:	0f b6 c0             	movzx  eax,al
  64ebf1:	83 c0 01             	add    eax,0x1
  64ebf4:	48 63 d0             	movsxd rdx,eax
  64ebf7:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  64ebfb:	48 8d 48 01          	lea    rcx,[rax+0x1]
  64ebff:	48 8b 85 30 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd0]
  64ec06:	48 89 c6             	mov    rsi,rax
  64ec09:	48 89 cf             	mov    rdi,rcx
  64ec0c:	e8 b7 d3 df ff       	call   44bfc8 <memcpy@plt>
  64ec11:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  64ec14:	48 63 d0             	movsxd rdx,eax
  64ec17:	48 8d 85 50 ff ff ff 	lea    rax,[rbp-0xb0]
  64ec1e:	48 89 c6             	mov    rsi,rax
  64ec21:	48 8b 05 50 cd 83 01 	mov    rax,QWORD PTR [rip+0x183cd50]        # 1e8b978 <g_NewProtocolProcess@@Base-0x7bd128>
  64ec28:	48 89 c7             	mov    rdi,rax
  64ec2b:	e8 44 c2 00 00       	call   65ae74 <_ZN19KNewProtocolProcess18P_ProcessGMExecuteEPFbPKviEjjiPhi@@Base+0x7f0>
  64ec30:	c9                   	leave
  64ec31:	c3                   	ret
