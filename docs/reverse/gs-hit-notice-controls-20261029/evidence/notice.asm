
recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

000000000058ba7e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x5a1b0>:
  58ba7e:	55                   	push   rbp
  58ba7f:	48 89 e5             	mov    rbp,rsp
  58ba82:	53                   	push   rbx
  58ba83:	48 83 ec 38          	sub    rsp,0x38
  58ba87:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  58ba8b:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  58ba8f:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  58ba94:	0f 84 02 02 00 00    	je     58bc9c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x5a3ce>
  58ba9a:	48 c7 45 d8 00 00 00 	mov    QWORD PTR [rbp-0x28],0x0
  58baa1:	00 
  58baa2:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  58baa6:	48 8b 00             	mov    rax,QWORD PTR [rax]
  58baa9:	48 83 c0 10          	add    rax,0x10
  58baad:	48 8b 00             	mov    rax,QWORD PTR [rax]
  58bab0:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  58bab4:	48 89 d7             	mov    rdi,rdx
  58bab7:	ff d0                	call   rax
  58bab9:	85 c0                	test   eax,eax
  58babb:	0f 95 c0             	setne  al
  58babe:	84 c0                	test   al,al
  58bac0:	74 0a                	je     58bacc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x5a1fe>
  58bac2:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  58bac6:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  58baca:	eb 46                	jmp    58bb12 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x5a244>
  58bacc:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  58bad0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  58bad3:	48 83 c0 08          	add    rax,0x8
  58bad7:	48 8b 00             	mov    rax,QWORD PTR [rax]
  58bada:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  58bade:	48 89 d7             	mov    rdi,rdx
  58bae1:	ff d0                	call   rax
  58bae3:	85 c0                	test   eax,eax
  58bae5:	0f 95 c0             	setne  al
  58bae8:	84 c0                	test   al,al
  58baea:	74 26                	je     58bb12 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x5a244>
  58baec:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  58baf0:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  58baf6:	48 8b 05 cb 29 90 01 	mov    rax,QWORD PTR [rip+0x19029cb]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  58bafd:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  58bb04:	89 d6                	mov    esi,edx
  58bb06:	48 89 c7             	mov    rdi,rax
  58bb09:	e8 20 f9 f2 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  58bb0e:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  58bb12:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  58bb17:	74 4f                	je     58bb68 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x5a29a>
  58bb19:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  58bb1d:	48 8b 80 a8 00 00 00 	mov    rax,QWORD PTR [rax+0xa8]
  58bb24:	48 85 c0             	test   rax,rax
  58bb27:	74 3f                	je     58bb68 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x5a29a>
  58bb29:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  58bb2d:	48 8b 80 b8 00 00 00 	mov    rax,QWORD PTR [rax+0xb8]
  58bb34:	be 05 00 00 00       	mov    esi,0x5
  58bb39:	48 89 c7             	mov    rdi,rax
  58bb3c:	e8 c5 8d f4 ff       	call   4d4906 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1588c>
  58bb41:	85 c0                	test   eax,eax
  58bb43:	75 23                	jne    58bb68 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x5a29a>
  58bb45:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  58bb49:	48 8b 80 b8 00 00 00 	mov    rax,QWORD PTR [rax+0xb8]
  58bb50:	be 06 00 00 00       	mov    esi,0x6
  58bb55:	48 89 c7             	mov    rdi,rax
  58bb58:	e8 a9 8d f4 ff       	call   4d4906 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1588c>
  58bb5d:	85 c0                	test   eax,eax
  58bb5f:	75 07                	jne    58bb68 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x5a29a>
  58bb61:	b8 01 00 00 00       	mov    eax,0x1
  58bb66:	eb 05                	jmp    58bb6d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x5a29f>
  58bb68:	b8 00 00 00 00       	mov    eax,0x0
  58bb6d:	84 c0                	test   al,al
  58bb6f:	0f 84 31 01 00 00    	je     58bca6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x5a3d8>
  58bb75:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  58bb79:	48 89 c7             	mov    rdi,rax
  58bb7c:	e8 3b 8d f4 ff       	call   4d48bc <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15842>
  58bb81:	89 c3                	mov    ebx,eax
  58bb83:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  58bb87:	48 8b 80 b8 00 00 00 	mov    rax,QWORD PTR [rax+0xb8]
  58bb8e:	48 89 c7             	mov    rdi,rax
  58bb91:	e8 26 8d f4 ff       	call   4d48bc <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15842>
  58bb96:	b9 00 00 00 00       	mov    ecx,0x0
  58bb9b:	89 da                	mov    edx,ebx
  58bb9d:	89 c6                	mov    esi,eax
  58bb9f:	48 8b 05 22 29 90 01 	mov    rax,QWORD PTR [rip+0x1902922]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  58bba6:	48 8d 78 28          	lea    rdi,[rax+0x28]
  58bbaa:	e8 5b d3 f3 ff       	call   4c8f0a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x9e90>
  58bbaf:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  58bbb2:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  58bbb5:	25 01 20 06 00       	and    eax,0x62001
  58bbba:	85 c0                	test   eax,eax
  58bbbc:	74 73                	je     58bc31 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x5a363>
  58bbbe:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  58bbc2:	48 89 c7             	mov    rdi,rax
  58bbc5:	e8 32 2b 04 00       	call   5ce6fc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9ce2e>
  58bbca:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  58bbce:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  58bbd3:	0f 84 c6 00 00 00    	je     58bc9f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x5a3d1>
  58bbd9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  58bbdd:	48 89 c7             	mov    rdi,rax
  58bbe0:	e8 6d 78 f5 ff       	call   4e3452 <_ZN12KNpcTemplateD1Ev@@Base+0xaca8>
  58bbe5:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  58bbe9:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  58bbee:	0f 84 ae 00 00 00    	je     58bca2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x5a3d4>
  58bbf4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  58bbf8:	48 89 c7             	mov    rdi,rax
  58bbfb:	e8 bc 8c f4 ff       	call   4d48bc <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15842>
  58bc00:	89 c3                	mov    ebx,eax
  58bc02:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  58bc06:	48 8b 80 b8 00 00 00 	mov    rax,QWORD PTR [rax+0xb8]
  58bc0d:	48 89 c7             	mov    rdi,rax
  58bc10:	e8 a7 8c f4 ff       	call   4d48bc <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15842>
  58bc15:	b9 00 00 00 00       	mov    ecx,0x0
  58bc1a:	89 da                	mov    edx,ebx
  58bc1c:	89 c6                	mov    esi,eax
  58bc1e:	48 8b 05 a3 28 90 01 	mov    rax,QWORD PTR [rip+0x19028a3]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  58bc25:	48 8d 78 28          	lea    rdi,[rax+0x28]
  58bc29:	e8 dc d2 f3 ff       	call   4c8f0a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x9e90>
  58bc2e:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  58bc31:	83 7d e4 08          	cmp    DWORD PTR [rbp-0x1c],0x8
  58bc35:	75 6e                	jne    58bca5 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x5a3d7>
  58bc37:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  58bc3b:	c7 40 2c 00 00 00 00 	mov    DWORD PTR [rax+0x2c],0x0
  58bc42:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  58bc46:	48 8b 80 a8 00 00 00 	mov    rax,QWORD PTR [rax+0xa8]
  58bc4d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  58bc50:	48 83 c0 08          	add    rax,0x8
  58bc54:	48 8b 00             	mov    rax,QWORD PTR [rax]
  58bc57:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  58bc5b:	48 83 c2 08          	add    rdx,0x8
  58bc5f:	48 89 d7             	mov    rdi,rdx
  58bc62:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  58bc66:	48 83 c2 04          	add    rdx,0x4
  58bc6a:	48 89 d6             	mov    rsi,rdx
  58bc6d:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  58bc71:	48 8b 92 b8 00 00 00 	mov    rdx,QWORD PTR [rdx+0xb8]
  58bc78:	48 89 d1             	mov    rcx,rdx
  58bc7b:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  58bc7f:	48 8b 9a a8 00 00 00 	mov    rbx,QWORD PTR [rdx+0xa8]
  58bc86:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  58bc8a:	49 89 f9             	mov    r9,rdi
  58bc8d:	49 89 f0             	mov    r8,rsi
  58bc90:	be 00 00 00 00       	mov    esi,0x0
  58bc95:	48 89 df             	mov    rdi,rbx
  58bc98:	ff d0                	call   rax
  58bc9a:	eb 0a                	jmp    58bca6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x5a3d8>
  58bc9c:	90                   	nop
  58bc9d:	eb 07                	jmp    58bca6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x5a3d8>
  58bc9f:	90                   	nop
  58bca0:	eb 04                	jmp    58bca6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x5a3d8>
  58bca2:	90                   	nop
  58bca3:	eb 01                	jmp    58bca6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x5a3d8>
  58bca5:	90                   	nop
  58bca6:	48 83 c4 38          	add    rsp,0x38
  58bcaa:	5b                   	pop    rbx
  58bcab:	c9                   	leave
  58bcac:	c3                   	ret
  58bcad:	90                   	nop
