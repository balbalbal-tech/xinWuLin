
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

000000000069f573 <_ZN10KMissleSetD1Ev@@Base+0xa281>:
  69f573:	c7 45 98 00 00 00 00 	mov    DWORD PTR [rbp-0x68],0x0
  69f57a:	c7 85 1c ff ff ff 00 	mov    DWORD PTR [rbp-0xe4],0x0
  69f581:	00 00 00 
  69f584:	c7 45 9c 00 00 00 00 	mov    DWORD PTR [rbp-0x64],0x0
  69f58b:	0f b6 85 f8 fe ff ff 	movzx  eax,BYTE PTR [rbp-0x108]
  69f592:	83 f0 01             	xor    eax,0x1
  69f595:	84 c0                	test   al,al
  69f597:	0f 84 fe 00 00 00    	je     69f69b <_ZN10KMissleSetD1Ev@@Base+0xa3a9>
  69f59d:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  69f5a4:	48 05 c0 01 00 00    	add    rax,0x1c0
  69f5aa:	be bd 00 00 00       	mov    esi,0xbd
  69f5af:	48 89 c7             	mov    rdi,rax
  69f5b2:	e8 83 52 e3 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  69f5b7:	89 45 98             	mov    DWORD PTR [rbp-0x68],eax
  69f5ba:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  69f5c1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  69f5c4:	48 83 c0 20          	add    rax,0x20
  69f5c8:	48 8b 00             	mov    rax,QWORD PTR [rax]
  69f5cb:	48 8b 8d 48 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xb8]
  69f5d2:	8b 95 00 ff ff ff    	mov    edx,DWORD PTR [rbp-0x100]
  69f5d8:	48 8b 9d 08 ff ff ff 	mov    rbx,QWORD PTR [rbp-0xf8]
  69f5df:	be 24 00 00 00       	mov    esi,0x24
  69f5e4:	48 89 df             	mov    rdi,rbx
  69f5e7:	ff d0                	call   rax
  69f5e9:	89 c3                	mov    ebx,eax
  69f5eb:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  69f5f2:	48 05 c0 01 00 00    	add    rax,0x1c0
  69f5f8:	be 0e 01 00 00       	mov    esi,0x10e
  69f5fd:	48 89 c7             	mov    rdi,rax
  69f600:	e8 35 52 e3 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  69f605:	89 da                	mov    edx,ebx
  69f607:	29 c2                	sub    edx,eax
  69f609:	89 d0                	mov    eax,edx
  69f60b:	89 85 1c ff ff ff    	mov    DWORD PTR [rbp-0xe4],eax
  69f611:	8b 85 00 ff ff ff    	mov    eax,DWORD PTR [rbp-0x100]
  69f617:	48 8b 8d 08 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xf8]
  69f61e:	48 63 d0             	movsxd rdx,eax
  69f621:	48 89 d0             	mov    rax,rdx
  69f624:	48 c1 e0 02          	shl    rax,0x2
  69f628:	48 01 d0             	add    rax,rdx
  69f62b:	48 01 c0             	add    rax,rax
  69f62e:	48 01 d0             	add    rax,rdx
  69f631:	48 c1 e0 05          	shl    rax,0x5
  69f635:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  69f639:	48 05 24 01 00 00    	add    rax,0x124
  69f63f:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  69f642:	89 45 9c             	mov    DWORD PTR [rbp-0x64],eax
  69f645:	c7 85 44 ff ff ff 00 	mov    DWORD PTR [rbp-0xbc],0x0
  69f64c:	00 00 00 
  69f64f:	48 8d 95 1c ff ff ff 	lea    rdx,[rbp-0xe4]
  69f656:	48 8d 85 44 ff ff ff 	lea    rax,[rbp-0xbc]
  69f65d:	48 89 d6             	mov    rsi,rdx
  69f660:	48 89 c7             	mov    rdi,rax
  69f663:	e8 d8 33 e0 ff       	call   4a2a40 <_ZN6KMutexD1Ev@@Base+0x47334>
  69f668:	8b 00                	mov    eax,DWORD PTR [rax]
  69f66a:	89 85 1c ff ff ff    	mov    DWORD PTR [rbp-0xe4],eax
  69f670:	8b 45 9c             	mov    eax,DWORD PTR [rbp-0x64]
  69f673:	89 c1                	mov    ecx,eax
  69f675:	0f af 4d 98          	imul   ecx,DWORD PTR [rbp-0x68]
  69f679:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  69f67e:	89 c8                	mov    eax,ecx
  69f680:	f7 ea                	imul   edx
  69f682:	c1 fa 05             	sar    edx,0x5
  69f685:	89 c8                	mov    eax,ecx
  69f687:	c1 f8 1f             	sar    eax,0x1f
  69f68a:	29 c2                	sub    edx,eax
  69f68c:	8b 85 1c ff ff ff    	mov    eax,DWORD PTR [rbp-0xe4]
  69f692:	8d 04 02             	lea    eax,[rdx+rax*1]
  69f695:	89 85 1c ff ff ff    	mov    DWORD PTR [rbp-0xe4],eax
  69f69b:	8b 85 1c ff ff ff    	mov    eax,DWORD PTR [rbp-0xe4]
  69f6a1:	85 c0                	test   eax,eax
  69f6a3:	0f 8e 11 01 00 00    	jle    69f7ba <_ZN10KMissleSetD1Ev@@Base+0xa4c8>
  69f6a9:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  69f6b0:	48 05 c0 01 00 00    	add    rax,0x1c0
  69f6b6:	be bd 00 00 00       	mov    esi,0xbd
  69f6bb:	48 89 c7             	mov    rdi,rax
  69f6be:	e8 77 51 e3 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  69f6c3:	8b 95 1c ff ff ff    	mov    edx,DWORD PTR [rbp-0xe4]
  69f6c9:	39 d0                	cmp    eax,edx
  69f6cb:	0f 9c c0             	setl   al
  69f6ce:	84 c0                	test   al,al
  69f6d0:	74 46                	je     69f718 <_ZN10KMissleSetD1Ev@@Base+0xa426>
  69f6d2:	80 bd fc fe ff ff 00 	cmp    BYTE PTR [rbp-0x104],0x0
  69f6d9:	74 0a                	je     69f6e5 <_ZN10KMissleSetD1Ev@@Base+0xa3f3>
  69f6db:	b8 00 00 00 00       	mov    eax,0x0
  69f6e0:	e9 0c 09 00 00       	jmp    69fff1 <_ZN10KMissleSetD1Ev@@Base+0xacff>
  69f6e5:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  69f6ec:	48 05 c0 01 00 00    	add    rax,0x1c0
  69f6f2:	b9 00 00 00 00       	mov    ecx,0x0
  69f6f7:	ba 00 00 00 00       	mov    edx,0x0
  69f6fc:	be bd 00 00 00       	mov    esi,0xbd
  69f701:	48 89 c7             	mov    rdi,rax
  69f704:	e8 d7 b4 f6 ff       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  69f709:	c7 85 5c ff ff ff 00 	mov    DWORD PTR [rbp-0xa4],0x0
  69f710:	00 00 00 
  69f713:	e9 a2 00 00 00       	jmp    69f7ba <_ZN10KMissleSetD1Ev@@Base+0xa4c8>
  69f718:	0f b6 85 fc fe ff ff 	movzx  eax,BYTE PTR [rbp-0x104]
  69f71f:	83 f0 01             	xor    eax,0x1
  69f722:	84 c0                	test   al,al
  69f724:	0f 84 90 00 00 00    	je     69f7ba <_ZN10KMissleSetD1Ev@@Base+0xa4c8>
  69f72a:	8b 85 1c ff ff ff    	mov    eax,DWORD PTR [rbp-0xe4]
  69f730:	89 c2                	mov    edx,eax
  69f732:	f7 da                	neg    edx
  69f734:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  69f73b:	48 05 c0 01 00 00    	add    rax,0x1c0
  69f741:	b9 01 00 00 00       	mov    ecx,0x1
  69f746:	be bd 00 00 00       	mov    esi,0xbd
  69f74b:	48 89 c7             	mov    rdi,rax
  69f74e:	e8 8d b4 f6 ff       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  69f753:	8b 85 00 ff ff ff    	mov    eax,DWORD PTR [rbp-0x100]
  69f759:	48 8b 8d 08 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xf8]
  69f760:	48 63 d0             	movsxd rdx,eax
  69f763:	48 89 d0             	mov    rax,rdx
  69f766:	48 c1 e0 02          	shl    rax,0x2
  69f76a:	48 01 d0             	add    rax,rdx
  69f76d:	48 01 c0             	add    rax,rax
  69f770:	48 01 d0             	add    rax,rdx
  69f773:	48 c1 e0 05          	shl    rax,0x5
  69f777:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  69f77b:	48 05 c4 00 00 00    	add    rax,0xc4
  69f781:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  69f784:	89 45 a0             	mov    DWORD PTR [rbp-0x60],eax
  69f787:	8b 85 1c ff ff ff    	mov    eax,DWORD PTR [rbp-0xe4]
  69f78d:	0f af 45 a0          	imul   eax,DWORD PTR [rbp-0x60]
  69f791:	89 45 a4             	mov    DWORD PTR [rbp-0x5c],eax
  69f794:	8b 45 a4             	mov    eax,DWORD PTR [rbp-0x5c]
  69f797:	0f b6 d0             	movzx  edx,al
  69f79a:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  69f7a1:	89 d6                	mov    esi,edx
  69f7a3:	48 89 c7             	mov    rdi,rax
  69f7a6:	e8 f1 7e f3 ff       	call   5d769c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5dce>
  69f7ab:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  69f7b2:	48 89 c7             	mov    rdi,rax
  69f7b5:	e8 1e ea f2 ff       	call   5ce1d8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c90a>
