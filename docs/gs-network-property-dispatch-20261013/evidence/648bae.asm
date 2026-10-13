
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000648bae <_ZN11KResListSvrD1Ev@@Base+0x1e9fe>:
  648bae:	55                   	push   rbp
  648baf:	48 89 e5             	mov    rbp,rsp
  648bb2:	53                   	push   rbx
  648bb3:	48 81 ec 68 01 00 00 	sub    rsp,0x168
  648bba:	48 89 bd 98 fe ff ff 	mov    QWORD PTR [rbp-0x168],rdi
  648bc1:	48 89 b5 90 fe ff ff 	mov    QWORD PTR [rbp-0x170],rsi
  648bc8:	48 8b 85 90 fe ff ff 	mov    rax,QWORD PTR [rbp-0x170]
  648bcf:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  648bd5:	83 f8 ff             	cmp    eax,0xffffffff
  648bd8:	0f 84 34 06 00 00    	je     649212 <_ZN11KResListSvrD1Ev@@Base+0x1f062>
  648bde:	48 8b 85 90 fe ff ff 	mov    rax,QWORD PTR [rbp-0x170]
  648be5:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  648beb:	48 8b 05 d6 58 84 01 	mov    rax,QWORD PTR [rip+0x18458d6]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  648bf2:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  648bf9:	89 d6                	mov    esi,edx
  648bfb:	48 89 c7             	mov    rdi,rax
  648bfe:	e8 2b 28 e7 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  648c03:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  648c07:	c6 85 a0 fe ff ff 23 	mov    BYTE PTR [rbp-0x160],0x23
  648c0e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  648c12:	48 8d 90 ac 00 00 00 	lea    rdx,[rax+0xac]
  648c19:	48 8d 85 a0 fe ff ff 	lea    rax,[rbp-0x160]
  648c20:	48 05 ac 00 00 00    	add    rax,0xac
  648c26:	48 89 d6             	mov    rsi,rdx
  648c29:	48 89 c7             	mov    rdi,rax
  648c2c:	e8 b7 27 e0 ff       	call   44b3e8 <strcpy@plt>
  648c31:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  648c35:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  648c38:	85 c0                	test   eax,eax
  648c3a:	79 28                	jns    648c64 <_ZN11KResListSvrD1Ev@@Base+0x1eab4>
  648c3c:	48 8b 85 90 fe ff ff 	mov    rax,QWORD PTR [rbp-0x170]
  648c43:	8b 80 48 71 08 00    	mov    eax,DWORD PTR [rax+0x87148]
  648c49:	89 85 d5 fe ff ff    	mov    DWORD PTR [rbp-0x12b],eax
  648c4f:	48 8b 85 90 fe ff ff 	mov    rax,QWORD PTR [rbp-0x170]
  648c56:	8b 80 4c 71 08 00    	mov    eax,DWORD PTR [rax+0x8714c]
  648c5c:	89 85 d5 fe ff ff    	mov    DWORD PTR [rbp-0x12b],eax
  648c62:	eb 30                	jmp    648c94 <_ZN11KResListSvrD1Ev@@Base+0x1eae4>
  648c64:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  648c68:	48 8d 95 a0 fe ff ff 	lea    rdx,[rbp-0x160]
  648c6f:	48 8d 4a 39          	lea    rcx,[rdx+0x39]
  648c73:	48 8d 95 a0 fe ff ff 	lea    rdx,[rbp-0x160]
  648c7a:	48 83 c2 35          	add    rdx,0x35
  648c7e:	48 89 c6             	mov    rsi,rax
  648c81:	48 8b 05 60 3d 84 01 	mov    rax,QWORD PTR [rip+0x1843d60]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  648c88:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  648c8f:	e8 6c 79 ff ff       	call   640600 <_ZN11KResListSvrD1Ev@@Base+0x16450>
  648c94:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  648c98:	ba 20 00 00 00       	mov    edx,0x20
  648c9d:	be 00 00 00 00       	mov    esi,0x0
  648ca2:	48 89 c7             	mov    rdi,rax
  648ca5:	e8 be 25 e0 ff       	call   44b268 <memset@plt>
  648caa:	48 8b 85 90 fe ff ff 	mov    rax,QWORD PTR [rbp-0x170]
  648cb1:	48 8d 90 c0 00 00 00 	lea    rdx,[rax+0xc0]
  648cb8:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  648cbc:	48 89 c6             	mov    rsi,rax
  648cbf:	48 89 d7             	mov    rdi,rdx
  648cc2:	e8 b7 86 fe ff       	call   63137e <_ZN11KResListSvrD1Ev@@Base+0x71ce>
  648cc7:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  648ccb:	48 8d 95 a0 fe ff ff 	lea    rdx,[rbp-0x160]
  648cd2:	48 8d 8a 8c 00 00 00 	lea    rcx,[rdx+0x8c]
  648cd9:	ba 20 00 00 00       	mov    edx,0x20
  648cde:	48 89 c6             	mov    rsi,rax
  648ce1:	48 89 cf             	mov    rdi,rcx
  648ce4:	e8 1f 23 e0 ff       	call   44b008 <strncpy@plt>
  648ce9:	c6 85 4b ff ff ff 00 	mov    BYTE PTR [rbp-0xb5],0x0
  648cf0:	48 8b 85 90 fe ff ff 	mov    rax,QWORD PTR [rbp-0x170]
  648cf7:	48 05 a0 01 00 00    	add    rax,0x1a0
  648cfd:	48 89 c7             	mov    rdi,rax
  648d00:	e8 19 3c ee ff       	call   52c91e <_ZN15KPlayerEventManD1Ev@@Base+0x1c8c8>
  648d05:	48 8d 95 a0 fe ff ff 	lea    rdx,[rbp-0x160]
  648d0c:	48 8d 4a 47          	lea    rcx,[rdx+0x47]
  648d10:	ba 20 00 00 00       	mov    edx,0x20
  648d15:	48 89 c6             	mov    rsi,rax
  648d18:	48 89 cf             	mov    rdi,rcx
  648d1b:	e8 e8 22 e0 ff       	call   44b008 <strncpy@plt>
  648d20:	c6 85 06 ff ff ff 00 	mov    BYTE PTR [rbp-0xfa],0x0
  648d27:	0f b6 85 e7 fe ff ff 	movzx  eax,BYTE PTR [rbp-0x119]
  648d2e:	84 c0                	test   al,al
  648d30:	74 15                	je     648d47 <_ZN11KResListSvrD1Ev@@Base+0x1eb97>
  648d32:	48 8d 85 a0 fe ff ff 	lea    rax,[rbp-0x160]
  648d39:	48 83 c0 47          	add    rax,0x47
  648d3d:	48 89 c7             	mov    rdi,rax
  648d40:	e8 a4 d9 90 00       	call   f566e9 <_ZN17KStateChessConfigD1Ev@@Base+0x2823>
  648d45:	eb 05                	jmp    648d4c <_ZN11KResListSvrD1Ev@@Base+0x1eb9c>
  648d47:	b8 00 00 00 00       	mov    eax,0x0
  648d4c:	89 45 ad             	mov    DWORD PTR [rbp-0x53],eax
  648d4f:	48 8b 85 90 fe ff ff 	mov    rax,QWORD PTR [rbp-0x170]
  648d56:	48 05 a0 01 00 00    	add    rax,0x1a0
  648d5c:	48 89 c7             	mov    rdi,rax
  648d5f:	e8 48 01 01 00       	call   658eac <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0xe38c>
  648d64:	48 85 c0             	test   rax,rax
  648d67:	0f 95 c0             	setne  al
  648d6a:	84 c0                	test   al,al
  648d6c:	74 32                	je     648da0 <_ZN11KResListSvrD1Ev@@Base+0x1ebf0>
  648d6e:	48 8b 85 90 fe ff ff 	mov    rax,QWORD PTR [rbp-0x170]
  648d75:	48 05 a0 01 00 00    	add    rax,0x1a0
  648d7b:	48 89 c7             	mov    rdi,rax
  648d7e:	e8 29 01 01 00       	call   658eac <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0xe38c>
  648d83:	48 8d 95 a0 fe ff ff 	lea    rdx,[rbp-0x160]
  648d8a:	48 8d 4a 67          	lea    rcx,[rdx+0x67]
  648d8e:	ba 20 00 00 00       	mov    edx,0x20
  648d93:	48 89 c6             	mov    rsi,rax
  648d96:	48 89 cf             	mov    rdi,rcx
  648d99:	e8 6a 22 e0 ff       	call   44b008 <strncpy@plt>
  648d9e:	eb 1f                	jmp    648dbf <_ZN11KResListSvrD1Ev@@Base+0x1ec0f>
  648da0:	48 8d 85 a0 fe ff ff 	lea    rax,[rbp-0x160]
  648da7:	48 83 c0 67          	add    rax,0x67
  648dab:	ba 20 00 00 00       	mov    edx,0x20
  648db0:	48 8d 35 e9 e8 d5 00 	lea    rsi,[rip+0xd5e8e9]        # 13a76a0 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x441a0>
  648db7:	48 89 c7             	mov    rdi,rax
  648dba:	e8 49 22 e0 ff       	call   44b008 <strncpy@plt>
  648dbf:	c6 85 26 ff ff ff 00 	mov    BYTE PTR [rbp-0xda],0x0
  648dc6:	48 8b 85 90 fe ff ff 	mov    rax,QWORD PTR [rbp-0x170]
  648dcd:	48 05 a0 01 00 00    	add    rax,0x1a0
  648dd3:	48 89 c7             	mov    rdi,rax
  648dd6:	e8 89 00 01 00       	call   658e64 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0xe344>
  648ddb:	89 85 27 ff ff ff    	mov    DWORD PTR [rbp-0xd9],eax
  648de1:	48 8b 85 90 fe ff ff 	mov    rax,QWORD PTR [rbp-0x170]
  648de8:	48 05 a0 01 00 00    	add    rax,0x1a0
  648dee:	48 89 c7             	mov    rdi,rax
  648df1:	e8 5c 00 01 00       	call   658e52 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0xe332>
  648df6:	88 85 2b ff ff ff    	mov    BYTE PTR [rbp-0xd5],al
  648dfc:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  648e00:	48 89 c7             	mov    rdi,rax
  648e03:	e8 c2 10 e7 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  648e08:	89 85 a3 fe ff ff    	mov    DWORD PTR [rbp-0x15d],eax
  648e0e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  648e12:	0f b6 80 d0 00 00 00 	movzx  eax,BYTE PTR [rax+0xd0]
  648e19:	88 85 a8 fe ff ff    	mov    BYTE PTR [rbp-0x158],al
  648e1f:	48 8b 85 90 fe ff ff 	mov    rax,QWORD PTR [rbp-0x170]
  648e26:	48 05 a8 03 00 00    	add    rax,0x3a8
  648e2c:	be 02 00 00 00       	mov    esi,0x2
  648e31:	48 89 c7             	mov    rdi,rax
  648e34:	e8 4b bb e8 ff       	call   4d4984 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1590a>
  648e39:	89 85 df fe ff ff    	mov    DWORD PTR [rbp-0x121],eax
  648e3f:	48 8b 85 90 fe ff ff 	mov    rax,QWORD PTR [rbp-0x170]
  648e46:	48 05 a8 03 00 00    	add    rax,0x3a8
  648e4c:	be 03 00 00 00       	mov    esi,0x3
  648e51:	48 89 c7             	mov    rdi,rax
  648e54:	e8 2b bb e8 ff       	call   4d4984 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1590a>
  648e59:	89 85 e3 fe ff ff    	mov    DWORD PTR [rbp-0x11d],eax
  648e5f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  648e63:	48 05 c0 01 00 00    	add    rax,0x1c0
  648e69:	be 01 00 00 00       	mov    esi,0x1
  648e6e:	48 89 c7             	mov    rdi,rax
  648e71:	e8 c4 b9 e8 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  648e76:	89 85 bf fe ff ff    	mov    DWORD PTR [rbp-0x141],eax
  648e7c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  648e80:	48 05 c0 01 00 00    	add    rax,0x1c0
  648e86:	be 02 00 00 00       	mov    esi,0x2
  648e8b:	48 89 c7             	mov    rdi,rax
  648e8e:	e8 a7 b9 e8 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  648e93:	89 85 c3 fe ff ff    	mov    DWORD PTR [rbp-0x13d],eax
  648e99:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  648e9d:	0f b6 80 d1 00 00 00 	movzx  eax,BYTE PTR [rax+0xd1]
  648ea4:	88 85 a7 fe ff ff    	mov    BYTE PTR [rbp-0x159],al
  648eaa:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  648eae:	48 05 c0 01 00 00    	add    rax,0x1c0
  648eb4:	be 0e 00 00 00       	mov    esi,0xe
  648eb9:	48 89 c7             	mov    rdi,rax
  648ebc:	e8 79 b9 e8 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  648ec1:	89 85 c7 fe ff ff    	mov    DWORD PTR [rbp-0x139],eax
  648ec7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  648ecb:	48 05 c0 01 00 00    	add    rax,0x1c0
  648ed1:	be 0f 00 00 00       	mov    esi,0xf
  648ed6:	48 89 c7             	mov    rdi,rax
  648ed9:	e8 5c b9 e8 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  648ede:	89 85 cb fe ff ff    	mov    DWORD PTR [rbp-0x135],eax
  648ee4:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  648ee8:	48 05 c0 01 00 00    	add    rax,0x1c0
  648eee:	be 10 00 00 00       	mov    esi,0x10
  648ef3:	48 89 c7             	mov    rdi,rax
  648ef6:	e8 3f b9 e8 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  648efb:	66 89 85 cf fe ff ff 	mov    WORD PTR [rbp-0x131],ax
  648f02:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  648f06:	48 05 c0 01 00 00    	add    rax,0x1c0
  648f0c:	be 11 00 00 00       	mov    esi,0x11
  648f11:	48 89 c7             	mov    rdi,rax
  648f14:	e8 21 b9 e8 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  648f19:	66 89 85 d1 fe ff ff 	mov    WORD PTR [rbp-0x12f],ax
  648f20:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  648f24:	48 05 c0 01 00 00    	add    rax,0x1c0
  648f2a:	be 17 00 00 00       	mov    esi,0x17
  648f2f:	48 89 c7             	mov    rdi,rax
  648f32:	e8 03 b9 e8 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  648f37:	66 89 85 d3 fe ff ff 	mov    WORD PTR [rbp-0x12d],ax
  648f3e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  648f42:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  648f49:	88 85 a9 fe ff ff    	mov    BYTE PTR [rbp-0x157],al
  648f4f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  648f53:	0f b6 80 d2 00 00 00 	movzx  eax,BYTE PTR [rax+0xd2]
  648f5a:	88 85 aa fe ff ff    	mov    BYTE PTR [rbp-0x156],al
  648f60:	48 8b 85 90 fe ff ff 	mov    rax,QWORD PTR [rbp-0x170]
  648f67:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  648f6d:	48 89 c7             	mov    rdi,rax
  648f70:	e8 45 f9 ec ff       	call   5188ba <_ZN15KPlayerEventManD1Ev@@Base+0x8864>
  648f75:	88 85 ac fe ff ff    	mov    BYTE PTR [rbp-0x154],al
  648f7b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  648f7f:	48 8b 80 00 18 00 00 	mov    rax,QWORD PTR [rax+0x1800]
  648f86:	48 89 85 ad fe ff ff 	mov    QWORD PTR [rbp-0x153],rax
  648f8d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  648f91:	48 05 c0 01 00 00    	add    rax,0x1c0
  648f97:	be 12 00 00 00       	mov    esi,0x12
  648f9c:	48 89 c7             	mov    rdi,rax
  648f9f:	e8 96 b8 e8 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  648fa4:	66 89 85 b5 fe ff ff 	mov    WORD PTR [rbp-0x14b],ax
  648fab:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  648faf:	48 05 c0 01 00 00    	add    rax,0x1c0
  648fb5:	be 13 00 00 00       	mov    esi,0x13
  648fba:	48 89 c7             	mov    rdi,rax
  648fbd:	e8 78 b8 e8 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  648fc2:	66 89 85 b7 fe ff ff 	mov    WORD PTR [rbp-0x149],ax
  648fc9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  648fcd:	48 05 c0 01 00 00    	add    rax,0x1c0
  648fd3:	be 14 00 00 00       	mov    esi,0x14
  648fd8:	48 89 c7             	mov    rdi,rax
  648fdb:	e8 5a b8 e8 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  648fe0:	66 89 85 b9 fe ff ff 	mov    WORD PTR [rbp-0x147],ax
  648fe7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  648feb:	48 05 c0 01 00 00    	add    rax,0x1c0
  648ff1:	be 15 00 00 00       	mov    esi,0x15
  648ff6:	48 89 c7             	mov    rdi,rax
  648ff9:	e8 3c b8 e8 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  648ffe:	66 89 85 bb fe ff ff 	mov    WORD PTR [rbp-0x145],ax
  649005:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  649009:	48 05 c0 01 00 00    	add    rax,0x1c0
  64900f:	be 16 00 00 00       	mov    esi,0x16
  649014:	48 89 c7             	mov    rdi,rax
  649017:	e8 1e b8 e8 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  64901c:	66 89 85 bd fe ff ff 	mov    WORD PTR [rbp-0x143],ax
  649023:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  649027:	8b 80 2c 18 00 00    	mov    eax,DWORD PTR [rax+0x182c]
  64902d:	89 45 99             	mov    DWORD PTR [rbp-0x67],eax
  649030:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  649034:	8b 80 34 18 00 00    	mov    eax,DWORD PTR [rax+0x1834]
  64903a:	89 45 9d             	mov    DWORD PTR [rbp-0x63],eax
  64903d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  649041:	8b 80 34 18 00 00    	mov    eax,DWORD PTR [rax+0x1834]
  649047:	89 45 a1             	mov    DWORD PTR [rbp-0x5f],eax
  64904a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  64904e:	8b 80 38 18 00 00    	mov    eax,DWORD PTR [rax+0x1838]
  649054:	89 45 a5             	mov    DWORD PTR [rbp-0x5b],eax
  649057:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  64905b:	8b 80 38 18 00 00    	mov    eax,DWORD PTR [rax+0x1838]
  649061:	89 45 a9             	mov    DWORD PTR [rbp-0x57],eax
  649064:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  649068:	48 8b 85 98 fe ff ff 	mov    rax,QWORD PTR [rbp-0x168]
  64906f:	48 89 d6             	mov    rsi,rdx
  649072:	48 89 c7             	mov    rdi,rax
  649075:	e8 aa 55 00 00       	call   64e624 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x3b04>
  64907a:	66 89 85 dd fe ff ff 	mov    WORD PTR [rbp-0x123],ax
  649081:	48 8b 85 90 fe ff ff 	mov    rax,QWORD PTR [rbp-0x170]
  649088:	8b 80 84 71 08 00    	mov    eax,DWORD PTR [rax+0x87184]
  64908e:	66 89 45 8e          	mov    WORD PTR [rbp-0x72],ax
  649092:	48 8b 85 90 fe ff ff 	mov    rax,QWORD PTR [rbp-0x170]
  649099:	8b 80 38 68 00 00    	mov    eax,DWORD PTR [rax+0x6838]
  64909f:	88 45 90             	mov    BYTE PTR [rbp-0x70],al
  6490a2:	48 8b 85 90 fe ff ff 	mov    rax,QWORD PTR [rbp-0x170]
  6490a9:	8b 80 3c 68 00 00    	mov    eax,DWORD PTR [rax+0x683c]
  6490af:	89 45 91             	mov    DWORD PTR [rbp-0x6f],eax
  6490b2:	48 8b 85 90 fe ff ff 	mov    rax,QWORD PTR [rbp-0x170]
  6490b9:	8b 80 40 68 00 00    	mov    eax,DWORD PTR [rax+0x6840]
  6490bf:	89 45 95             	mov    DWORD PTR [rbp-0x6b],eax
  6490c2:	48 8d 85 a0 fe ff ff 	lea    rax,[rbp-0x160]
  6490c9:	48 8d 88 cc 00 00 00 	lea    rcx,[rax+0xcc]
  6490d0:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6490d4:	ba 20 00 00 00       	mov    edx,0x20
  6490d9:	48 89 ce             	mov    rsi,rcx
  6490dc:	48 89 c7             	mov    rdi,rax
  6490df:	e8 56 4b f8 ff       	call   5cdc3a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c36c>
  6490e4:	66 c7 45 8c 00 00    	mov    WORD PTR [rbp-0x74],0x0
  6490ea:	48 8b 05 d7 53 84 01 	mov    rax,QWORD PTR [rip+0x18453d7]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6490f1:	0f b6 80 c9 09 13 00 	movzx  eax,BYTE PTR [rax+0x1309c9]
  6490f8:	84 c0                	test   al,al
  6490fa:	74 0b                	je     649107 <_ZN11KResListSvrD1Ev@@Base+0x1ef57>
  6490fc:	0f b7 45 8c          	movzx  eax,WORD PTR [rbp-0x74]
  649100:	83 c8 01             	or     eax,0x1
  649103:	66 89 45 8c          	mov    WORD PTR [rbp-0x74],ax
  649107:	48 8b 05 ba 53 84 01 	mov    rax,QWORD PTR [rip+0x18453ba]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  64910e:	0f b6 80 ca 09 13 00 	movzx  eax,BYTE PTR [rax+0x1309ca]
  649115:	84 c0                	test   al,al
  649117:	74 0b                	je     649124 <_ZN11KResListSvrD1Ev@@Base+0x1ef74>
  649119:	0f b7 45 8c          	movzx  eax,WORD PTR [rbp-0x74]
  64911d:	83 c8 02             	or     eax,0x2
  649120:	66 89 45 8c          	mov    WORD PTR [rbp-0x74],ax
  649124:	48 8b 05 9d 53 84 01 	mov    rax,QWORD PTR [rip+0x184539d]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  64912b:	0f b6 80 cb 09 13 00 	movzx  eax,BYTE PTR [rax+0x1309cb]
  649132:	84 c0                	test   al,al
  649134:	74 0b                	je     649141 <_ZN11KResListSvrD1Ev@@Base+0x1ef91>
  649136:	0f b7 45 8c          	movzx  eax,WORD PTR [rbp-0x74]
  64913a:	83 c8 04             	or     eax,0x4
  64913d:	66 89 45 8c          	mov    WORD PTR [rbp-0x74],ax
  649141:	48 8b 05 80 53 84 01 	mov    rax,QWORD PTR [rip+0x1845380]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  649148:	0f b6 80 cc 09 13 00 	movzx  eax,BYTE PTR [rax+0x1309cc]
  64914f:	84 c0                	test   al,al
  649151:	74 0b                	je     64915e <_ZN11KResListSvrD1Ev@@Base+0x1efae>
  649153:	0f b7 45 8c          	movzx  eax,WORD PTR [rbp-0x74]
  649157:	83 c8 08             	or     eax,0x8
  64915a:	66 89 45 8c          	mov    WORD PTR [rbp-0x74],ax
  64915e:	48 8b 05 63 53 84 01 	mov    rax,QWORD PTR [rip+0x1845363]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  649165:	0f b6 80 cd 09 13 00 	movzx  eax,BYTE PTR [rax+0x1309cd]
  64916c:	84 c0                	test   al,al
  64916e:	74 0b                	je     64917b <_ZN11KResListSvrD1Ev@@Base+0x1efcb>
  649170:	0f b7 45 8c          	movzx  eax,WORD PTR [rbp-0x74]
  649174:	83 c8 10             	or     eax,0x10
  649177:	66 89 45 8c          	mov    WORD PTR [rbp-0x74],ax
  64917b:	48 8b 05 46 53 84 01 	mov    rax,QWORD PTR [rip+0x1845346]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  649182:	0f b6 80 da 09 13 00 	movzx  eax,BYTE PTR [rax+0x1309da]
  649189:	84 c0                	test   al,al
  64918b:	74 0b                	je     649198 <_ZN11KResListSvrD1Ev@@Base+0x1efe8>
  64918d:	0f b7 45 8c          	movzx  eax,WORD PTR [rbp-0x74]
  649191:	83 c8 20             	or     eax,0x20
  649194:	66 89 45 8c          	mov    WORD PTR [rbp-0x74],ax
  649198:	48 8b 05 29 53 84 01 	mov    rax,QWORD PTR [rip+0x1845329]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  64919f:	0f b6 80 e0 09 13 00 	movzx  eax,BYTE PTR [rax+0x1309e0]
  6491a6:	84 c0                	test   al,al
  6491a8:	74 0b                	je     6491b5 <_ZN11KResListSvrD1Ev@@Base+0x1f005>
  6491aa:	0f b7 45 8c          	movzx  eax,WORD PTR [rbp-0x74]
  6491ae:	83 c8 40             	or     eax,0x40
  6491b1:	66 89 45 8c          	mov    WORD PTR [rbp-0x74],ax
  6491b5:	48 8b 05 0c 53 84 01 	mov    rax,QWORD PTR [rip+0x184530c]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6491bc:	0f b6 80 e4 09 13 00 	movzx  eax,BYTE PTR [rax+0x1309e4]
  6491c3:	84 c0                	test   al,al
  6491c5:	74 0a                	je     6491d1 <_ZN11KResListSvrD1Ev@@Base+0x1f021>
  6491c7:	0f b7 45 8c          	movzx  eax,WORD PTR [rbp-0x74]
  6491cb:	0c 80                	or     al,0x80
  6491cd:	66 89 45 8c          	mov    WORD PTR [rbp-0x74],ax
  6491d1:	48 8b 05 f0 52 84 01 	mov    rax,QWORD PTR [rip+0x18452f0]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6491d8:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  6491df:	48 85 c0             	test   rax,rax
  6491e2:	74 2e                	je     649212 <_ZN11KResListSvrD1Ev@@Base+0x1f062>
  6491e4:	48 8b 05 dd 52 84 01 	mov    rax,QWORD PTR [rip+0x18452dd]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6491eb:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  6491f2:	48 8b 95 90 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x170]
  6491f9:	8b 8a fc 02 00 00    	mov    ecx,DWORD PTR [rdx+0x2fc]
  6491ff:	48 8d 9d a0 fe ff ff 	lea    rbx,[rbp-0x160]
  649206:	ba 11 01 00 00       	mov    edx,0x111
  64920b:	48 89 de             	mov    rsi,rbx
  64920e:	89 cf                	mov    edi,ecx
  649210:	ff d0                	call   rax
  649212:	48 81 c4 68 01 00 00 	add    rsp,0x168
  649219:	5b                   	pop    rbx
  64921a:	c9                   	leave
  64921b:	c3                   	ret
