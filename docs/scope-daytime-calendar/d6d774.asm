
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000d6d774 <_ZN12KEventCenterD1Ev@@Base+0x20c>:
  d6d774:	55                   	push   rbp
  d6d775:	48 89 e5             	mov    rbp,rsp
  d6d778:	53                   	push   rbx
  d6d779:	48 81 ec 18 01 00 00 	sub    rsp,0x118
  d6d780:	48 89 bd f8 fe ff ff 	mov    QWORD PTR [rbp-0x108],rdi
  d6d787:	48 89 b5 f0 fe ff ff 	mov    QWORD PTR [rbp-0x110],rsi
  d6d78e:	48 89 8d 58 ff ff ff 	mov    QWORD PTR [rbp-0xa8],rcx
  d6d795:	4c 89 85 60 ff ff ff 	mov    QWORD PTR [rbp-0xa0],r8
  d6d79c:	4c 89 8d 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],r9
  d6d7a3:	0f b6 c0             	movzx  eax,al
  d6d7a6:	48 8d 0c 85 00 00 00 	lea    rcx,[rax*4+0x0]
  d6d7ad:	00 
  d6d7ae:	48 8d 05 29 00 00 00 	lea    rax,[rip+0x29]        # d6d7de <_ZN12KEventCenterD1Ev@@Base+0x276>
  d6d7b5:	48 29 c8             	sub    rax,rcx
  d6d7b8:	48 8d 4d ef          	lea    rcx,[rbp-0x11]
  d6d7bc:	ff e0                	jmp    rax
  d6d7be:	0f 29 79 f1          	movaps XMMWORD PTR [rcx-0xf],xmm7
  d6d7c2:	0f 29 71 e1          	movaps XMMWORD PTR [rcx-0x1f],xmm6
  d6d7c6:	0f 29 69 d1          	movaps XMMWORD PTR [rcx-0x2f],xmm5
  d6d7ca:	0f 29 61 c1          	movaps XMMWORD PTR [rcx-0x3f],xmm4
  d6d7ce:	0f 29 59 b1          	movaps XMMWORD PTR [rcx-0x4f],xmm3
  d6d7d2:	0f 29 51 a1          	movaps XMMWORD PTR [rcx-0x5f],xmm2
  d6d7d6:	0f 29 49 91          	movaps XMMWORD PTR [rcx-0x6f],xmm1
  d6d7da:	0f 29 41 81          	movaps XMMWORD PTR [rcx-0x7f],xmm0
  d6d7de:	48 89 95 e8 fe ff ff 	mov    QWORD PTR [rbp-0x118],rdx
  d6d7e5:	c7 85 1c ff ff ff 00 	mov    DWORD PTR [rbp-0xe4],0x0
  d6d7ec:	00 00 00 
  d6d7ef:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  d6d7f6:	c7 00 18 00 00 00    	mov    DWORD PTR [rax],0x18
  d6d7fc:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  d6d803:	c7 40 04 30 00 00 00 	mov    DWORD PTR [rax+0x4],0x30
  d6d80a:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  d6d811:	48 8d 55 10          	lea    rdx,[rbp+0x10]
  d6d815:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  d6d819:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  d6d820:	48 8d 95 40 ff ff ff 	lea    rdx,[rbp-0xc0]
  d6d827:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  d6d82b:	8b 85 00 ff ff ff    	mov    eax,DWORD PTR [rbp-0x100]
  d6d831:	83 f8 2f             	cmp    eax,0x2f
  d6d834:	77 24                	ja     d6d85a <_ZN12KEventCenterD1Ev@@Base+0x2f2>
  d6d836:	48 8b 95 10 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xf0]
  d6d83d:	8b 85 00 ff ff ff    	mov    eax,DWORD PTR [rbp-0x100]
  d6d843:	89 c0                	mov    eax,eax
  d6d845:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  d6d849:	8b 95 00 ff ff ff    	mov    edx,DWORD PTR [rbp-0x100]
  d6d84f:	83 c2 08             	add    edx,0x8
  d6d852:	89 95 00 ff ff ff    	mov    DWORD PTR [rbp-0x100],edx
  d6d858:	eb 15                	jmp    d6d86f <_ZN12KEventCenterD1Ev@@Base+0x307>
  d6d85a:	48 8b 95 08 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xf8]
  d6d861:	48 89 d0             	mov    rax,rdx
  d6d864:	48 83 c2 08          	add    rdx,0x8
  d6d868:	48 89 95 08 ff ff ff 	mov    QWORD PTR [rbp-0xf8],rdx
  d6d86f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  d6d872:	48 89 85 20 ff ff ff 	mov    QWORD PTR [rbp-0xe0],rax
  d6d879:	48 8b 8d 20 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xe0]
  d6d880:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  d6d887:	ba 01 00 00 00       	mov    edx,0x1
  d6d88c:	48 89 ce             	mov    rsi,rcx
  d6d88f:	48 89 c7             	mov    rdi,rax
  d6d892:	e8 69 0a 00 00       	call   d6e300 <_ZN12KEventCenterD1Ev@@Base+0xd98>
  d6d897:	89 85 28 ff ff ff    	mov    DWORD PTR [rbp-0xd8],eax
  d6d89d:	8b 95 28 ff ff ff    	mov    edx,DWORD PTR [rbp-0xd8]
  d6d8a3:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  d6d8aa:	89 d6                	mov    esi,edx
  d6d8ac:	48 89 c7             	mov    rdi,rax
  d6d8af:	e8 5c 11 00 00       	call   d6ea10 <_ZN12KEventCenterD1Ev@@Base+0x14a8>
  d6d8b4:	89 85 2c ff ff ff    	mov    DWORD PTR [rbp-0xd4],eax
  d6d8ba:	83 bd 2c ff ff ff 00 	cmp    DWORD PTR [rbp-0xd4],0x0
  d6d8c1:	7f 27                	jg     d6d8ea <_ZN12KEventCenterD1Ev@@Base+0x382>
  d6d8c3:	83 bd 2c ff ff ff 00 	cmp    DWORD PTR [rbp-0xd4],0x0
  d6d8ca:	75 14                	jne    d6d8e0 <_ZN12KEventCenterD1Ev@@Base+0x378>
  d6d8cc:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  d6d8d3:	be 01 00 00 00       	mov    esi,0x1
  d6d8d8:	48 89 c7             	mov    rdi,rax
  d6d8db:	e8 80 13 00 00       	call   d6ec60 <_ZN12KEventCenterD1Ev@@Base+0x16f8>
  d6d8e0:	b8 00 00 00 00       	mov    eax,0x0
  d6d8e5:	e9 41 01 00 00       	jmp    d6da2b <_ZN12KEventCenterD1Ev@@Base+0x4c3>
  d6d8ea:	48 83 bd f0 fe ff ff 	cmp    QWORD PTR [rbp-0x110],0x0
  d6d8f1:	00 
  d6d8f2:	74 28                	je     d6d91c <_ZN12KEventCenterD1Ev@@Base+0x3b4>
  d6d8f4:	48 8b 85 f0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x110]
  d6d8fb:	48 8b 00             	mov    rax,QWORD PTR [rax]
  d6d8fe:	48 83 c0 08          	add    rax,0x8
  d6d902:	48 8b 00             	mov    rax,QWORD PTR [rax]
  d6d905:	48 8b 95 f0 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x110]
  d6d90c:	48 89 d7             	mov    rdi,rdx
  d6d90f:	ff d0                	call   rax
  d6d911:	85 c0                	test   eax,eax
  d6d913:	74 07                	je     d6d91c <_ZN12KEventCenterD1Ev@@Base+0x3b4>
  d6d915:	b8 01 00 00 00       	mov    eax,0x1
  d6d91a:	eb 05                	jmp    d6d921 <_ZN12KEventCenterD1Ev@@Base+0x3b9>
  d6d91c:	b8 00 00 00 00       	mov    eax,0x0
  d6d921:	84 c0                	test   al,al
  d6d923:	74 6f                	je     d6d994 <_ZN12KEventCenterD1Ev@@Base+0x42c>
  d6d925:	48 8b 85 f0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x110]
  d6d92c:	48 89 85 30 ff ff ff 	mov    QWORD PTR [rbp-0xd0],rax
  d6d933:	8b 95 28 ff ff ff    	mov    edx,DWORD PTR [rbp-0xd8]
  d6d939:	48 8b 9d 30 ff ff ff 	mov    rbx,QWORD PTR [rbp-0xd0]
  d6d940:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  d6d947:	41 b8 00 00 00 00    	mov    r8d,0x0
  d6d94d:	b9 00 00 00 00       	mov    ecx,0x0
  d6d952:	48 89 de             	mov    rsi,rbx
  d6d955:	48 89 c7             	mov    rdi,rax
  d6d958:	e8 19 11 00 00       	call   d6ea76 <_ZN12KEventCenterD1Ev@@Base+0x150e>
  d6d95d:	89 85 3c ff ff ff    	mov    DWORD PTR [rbp-0xc4],eax
  d6d963:	48 83 bd 30 ff ff ff 	cmp    QWORD PTR [rbp-0xd0],0x0
  d6d96a:	00 
  d6d96b:	74 27                	je     d6d994 <_ZN12KEventCenterD1Ev@@Base+0x42c>
  d6d96d:	83 bd 3c ff ff ff 00 	cmp    DWORD PTR [rbp-0xc4],0x0
  d6d974:	75 1e                	jne    d6d994 <_ZN12KEventCenterD1Ev@@Base+0x42c>
  d6d976:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  d6d97d:	be 01 00 00 00       	mov    esi,0x1
  d6d982:	48 89 c7             	mov    rdi,rax
  d6d985:	e8 d6 12 00 00       	call   d6ec60 <_ZN12KEventCenterD1Ev@@Base+0x16f8>
  d6d98a:	b8 00 00 00 00       	mov    eax,0x0
  d6d98f:	e9 97 00 00 00       	jmp    d6da2b <_ZN12KEventCenterD1Ev@@Base+0x4c3>
  d6d994:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  d6d99b:	c7 00 18 00 00 00    	mov    DWORD PTR [rax],0x18
  d6d9a1:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  d6d9a8:	c7 40 04 30 00 00 00 	mov    DWORD PTR [rax+0x4],0x30
  d6d9af:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  d6d9b6:	48 8d 55 10          	lea    rdx,[rbp+0x10]
  d6d9ba:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  d6d9be:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  d6d9c5:	48 8d 95 40 ff ff ff 	lea    rdx,[rbp-0xc0]
  d6d9cc:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  d6d9d0:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  d6d9d7:	8b 58 04             	mov    ebx,DWORD PTR [rax+0x4]
  d6d9da:	48 8d 8d 00 ff ff ff 	lea    rcx,[rbp-0x100]
  d6d9e1:	48 8b 95 e8 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x118]
  d6d9e8:	48 8b 85 f0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x110]
  d6d9ef:	49 89 c9             	mov    r9,rcx
  d6d9f2:	49 89 d0             	mov    r8,rdx
  d6d9f5:	b9 00 00 00 00       	mov    ecx,0x0
  d6d9fa:	48 8d 15 23 b7 7a 00 	lea    rdx,[rip+0x7ab723]        # 1519124 <g_nFightTeamScriptFunsCount@@Base+0x1d558>
  d6da01:	89 de                	mov    esi,ebx
  d6da03:	48 89 c7             	mov    rdi,rax
  d6da06:	e8 0f 1d 00 00       	call   d6f71a <_ZN12KEventCenterD1Ev@@Base+0x21b2>
  d6da0b:	89 85 1c ff ff ff    	mov    DWORD PTR [rbp-0xe4],eax
  d6da11:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  d6da18:	be 00 00 00 00       	mov    esi,0x0
  d6da1d:	48 89 c7             	mov    rdi,rax
  d6da20:	e8 3b 12 00 00       	call   d6ec60 <_ZN12KEventCenterD1Ev@@Base+0x16f8>
  d6da25:	8b 85 1c ff ff ff    	mov    eax,DWORD PTR [rbp-0xe4]
  d6da2b:	48 81 c4 18 01 00 00 	add    rsp,0x118
  d6da32:	5b                   	pop    rbx
  d6da33:	c9                   	leave
  d6da34:	c3                   	ret
  d6da35:	90                   	nop
