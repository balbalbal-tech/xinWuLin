
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000051ec10 <_ZN15KPlayerEventManD1Ev@@Base+0xebba>:
  51ec10:	55                   	push   rbp
  51ec11:	48 89 e5             	mov    rbp,rsp
  51ec14:	48 83 ec 10          	sub    rsp,0x10
  51ec18:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  51ec1c:	48 8b 05 45 f3 96 01 	mov    rax,QWORD PTR [rip+0x196f345]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  51ec23:	48 89 c7             	mov    rdi,rax
  51ec26:	e8 5f 5e fb ff       	call   4d4a8a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15a10>
  51ec2b:	89 c2                	mov    edx,eax
  51ec2d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  51ec31:	8b 80 08 00 04 00    	mov    eax,DWORD PTR [rax+0x40008]
  51ec37:	89 d1                	mov    ecx,edx
  51ec39:	29 c1                	sub    ecx,eax
  51ec3b:	89 c8                	mov    eax,ecx
  51ec3d:	3d 48 3f 00 00       	cmp    eax,0x3f48
  51ec42:	76 74                	jbe    51ecb8 <_ZN15KPlayerEventManD1Ev@@Base+0xec62>
  51ec44:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  51ec48:	48 8b 80 10 00 04 00 	mov    rax,QWORD PTR [rax+0x40010]
  51ec4f:	48 85 c0             	test   rax,rax
  51ec52:	74 64                	je     51ecb8 <_ZN15KPlayerEventManD1Ev@@Base+0xec62>
  51ec54:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  51ec58:	48 8b 80 10 00 04 00 	mov    rax,QWORD PTR [rax+0x40010]
  51ec5f:	8b 80 78 01 00 00    	mov    eax,DWORD PTR [rax+0x178]
  51ec65:	85 c0                	test   eax,eax
  51ec67:	7e 4f                	jle    51ecb8 <_ZN15KPlayerEventManD1Ev@@Base+0xec62>
  51ec69:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  51ec6d:	48 8b 80 10 00 04 00 	mov    rax,QWORD PTR [rax+0x40010]
  51ec74:	48 89 c7             	mov    rdi,rax
  51ec77:	e8 78 e2 fb ff       	call   4dcef4 <_ZN12KNpcTemplateD1Ev@@Base+0x474a>
  51ec7c:	85 c0                	test   eax,eax
  51ec7e:	7e 38                	jle    51ecb8 <_ZN15KPlayerEventManD1Ev@@Base+0xec62>
  51ec80:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  51ec84:	48 8b 80 10 00 04 00 	mov    rax,QWORD PTR [rax+0x40010]
  51ec8b:	be 10 00 00 00       	mov    esi,0x10
  51ec90:	48 89 c7             	mov    rdi,rax
  51ec93:	e8 20 5d fb ff       	call   4d49b8 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1593e>
  51ec98:	85 c0                	test   eax,eax
  51ec9a:	75 1c                	jne    51ecb8 <_ZN15KPlayerEventManD1Ev@@Base+0xec62>
  51ec9c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  51eca0:	48 8b 80 10 00 04 00 	mov    rax,QWORD PTR [rax+0x40010]
  51eca7:	be 40 00 00 00       	mov    esi,0x40
  51ecac:	48 89 c7             	mov    rdi,rax
  51ecaf:	e8 04 5d fb ff       	call   4d49b8 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1593e>
  51ecb4:	85 c0                	test   eax,eax
  51ecb6:	74 07                	je     51ecbf <_ZN15KPlayerEventManD1Ev@@Base+0xec69>
  51ecb8:	b8 01 00 00 00       	mov    eax,0x1
  51ecbd:	eb 05                	jmp    51ecc4 <_ZN15KPlayerEventManD1Ev@@Base+0xec6e>
  51ecbf:	b8 00 00 00 00       	mov    eax,0x0
  51ecc4:	84 c0                	test   al,al
  51ecc6:	75 42                	jne    51ed0a <_ZN15KPlayerEventManD1Ev@@Base+0xecb4>
  51ecc8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  51eccc:	48 8b 80 10 00 04 00 	mov    rax,QWORD PTR [rax+0x40010]
  51ecd3:	48 89 c7             	mov    rdi,rax
  51ecd6:	e8 19 e2 fb ff       	call   4dcef4 <_ZN12KNpcTemplateD1Ev@@Base+0x474a>
  51ecdb:	89 c6                	mov    esi,eax
  51ecdd:	48 8b 05 e4 f7 96 01 	mov    rax,QWORD PTR [rip+0x196f7e4]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  51ece4:	48 8d 78 28          	lea    rdi,[rax+0x28]
  51ece8:	e8 7d e4 fa ff       	call   4cd16a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xe0f0>
  51eced:	48 8b 05 74 f2 96 01 	mov    rax,QWORD PTR [rip+0x196f274]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  51ecf4:	48 89 c7             	mov    rdi,rax
  51ecf7:	e8 8e 5d fb ff       	call   4d4a8a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15a10>
  51ecfc:	89 c2                	mov    edx,eax
  51ecfe:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  51ed02:	89 90 08 00 04 00    	mov    DWORD PTR [rax+0x40008],edx
  51ed08:	eb 01                	jmp    51ed0b <_ZN15KPlayerEventManD1Ev@@Base+0xecb5>
  51ed0a:	90                   	nop
  51ed0b:	c9                   	leave
  51ed0c:	c3                   	ret
