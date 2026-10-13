
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000007297b4 <_ZN17KSpecialAttribute18DamageLifeDirectlyEiP4KNpci@@Base>:
  7297b4:	55                   	push   rbp
  7297b5:	48 89 e5             	mov    rbp,rsp
  7297b8:	53                   	push   rbx
  7297b9:	48 83 ec 48          	sub    rsp,0x48
  7297bd:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  7297c1:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  7297c4:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  7297c8:	89 4d b4             	mov    DWORD PTR [rbp-0x4c],ecx
  7297cb:	83 7d b4 00          	cmp    DWORD PTR [rbp-0x4c],0x0
  7297cf:	0f 85 ab 01 00 00    	jne    729980 <_ZN17KSpecialAttribute18DamageLifeDirectlyEiP4KNpci@@Base+0x1cc>
  7297d5:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  7297d9:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  7297dc:	89 90 48 12 00 00    	mov    DWORD PTR [rax+0x1248],edx
  7297e2:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  7297e6:	48 05 c0 01 00 00    	add    rax,0x1c0
  7297ec:	be 02 00 00 00       	mov    esi,0x2
  7297f1:	48 89 c7             	mov    rdi,rax
  7297f4:	e8 41 b0 da ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  7297f9:	3b 45 c4             	cmp    eax,DWORD PTR [rbp-0x3c]
  7297fc:	0f 9c c0             	setl   al
  7297ff:	84 c0                	test   al,al
  729801:	74 1a                	je     72981d <_ZN17KSpecialAttribute18DamageLifeDirectlyEiP4KNpci@@Base+0x69>
  729803:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  729807:	48 05 c0 01 00 00    	add    rax,0x1c0
  72980d:	be 02 00 00 00       	mov    esi,0x2
  729812:	48 89 c7             	mov    rdi,rax
  729815:	e8 20 b0 da ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  72981a:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  72981d:	83 7d c4 00          	cmp    DWORD PTR [rbp-0x3c],0x0
  729821:	0f 8e 5a 01 00 00    	jle    729981 <_ZN17KSpecialAttribute18DamageLifeDirectlyEiP4KNpci@@Base+0x1cd>
  729827:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  72982a:	89 c2                	mov    edx,eax
  72982c:	f7 da                	neg    edx
  72982e:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  729832:	48 05 c0 01 00 00    	add    rax,0x1c0
  729838:	b9 01 00 00 00       	mov    ecx,0x1
  72983d:	be 02 00 00 00       	mov    esi,0x2
  729842:	48 89 c7             	mov    rdi,rax
  729845:	e8 96 13 ee ff       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  72984a:	c6 45 d0 35          	mov    BYTE PTR [rbp-0x30],0x35
  72984e:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  729852:	48 89 c7             	mov    rdi,rax
  729855:	e8 70 06 d9 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  72985a:	89 45 d1             	mov    DWORD PTR [rbp-0x2f],eax
  72985d:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  729860:	89 45 d5             	mov    DWORD PTR [rbp-0x2b],eax
  729863:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  729867:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  72986d:	83 f8 05             	cmp    eax,0x5
  729870:	75 07                	jne    729879 <_ZN17KSpecialAttribute18DamageLifeDirectlyEiP4KNpci@@Base+0xc5>
  729872:	b8 00 00 00 00       	mov    eax,0x0
  729877:	eb 05                	jmp    72987e <_ZN17KSpecialAttribute18DamageLifeDirectlyEiP4KNpci@@Base+0xca>
  729879:	b8 02 00 00 00       	mov    eax,0x2
  72987e:	88 45 d9             	mov    BYTE PTR [rbp-0x27],al
  729881:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  729885:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  729889:	41 b8 64 00 00 00    	mov    r8d,0x64
  72988f:	b9 0a 00 00 00       	mov    ecx,0xa
  729894:	48 89 c6             	mov    rsi,rax
  729897:	48 8b 05 4a 31 76 01 	mov    rax,QWORD PTR [rip+0x176314a]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  72989e:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  7298a5:	e8 a0 eb f1 ff       	call   64844a <_ZN11KResListSvrD1Ev@@Base+0x1e29a>
  7298aa:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  7298ae:	8b 80 4c 18 00 00    	mov    eax,DWORD PTR [rax+0x184c]
  7298b4:	85 c0                	test   eax,eax
  7298b6:	78 21                	js     7298d9 <_ZN17KSpecialAttribute18DamageLifeDirectlyEiP4KNpci@@Base+0x125>
  7298b8:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  7298bc:	8b 98 4c 18 00 00    	mov    ebx,DWORD PTR [rax+0x184c]
  7298c2:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  7298c6:	48 89 c7             	mov    rdi,rax
  7298c9:	e8 ee af da ff       	call   4d48bc <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15842>
  7298ce:	39 c3                	cmp    ebx,eax
  7298d0:	74 07                	je     7298d9 <_ZN17KSpecialAttribute18DamageLifeDirectlyEiP4KNpci@@Base+0x125>
  7298d2:	b8 01 00 00 00       	mov    eax,0x1
  7298d7:	eb 05                	jmp    7298de <_ZN17KSpecialAttribute18DamageLifeDirectlyEiP4KNpci@@Base+0x12a>
  7298d9:	b8 00 00 00 00       	mov    eax,0x0
  7298de:	84 c0                	test   al,al
  7298e0:	0f 84 9b 00 00 00    	je     729981 <_ZN17KSpecialAttribute18DamageLifeDirectlyEiP4KNpci@@Base+0x1cd>
  7298e6:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  7298ea:	8b 90 4c 18 00 00    	mov    edx,DWORD PTR [rax+0x184c]
  7298f0:	48 8b 05 d1 4b 76 01 	mov    rax,QWORD PTR [rip+0x1764bd1]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  7298f7:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  7298fe:	89 d6                	mov    esi,edx
  729900:	48 89 c7             	mov    rdi,rax
  729903:	e8 26 1b d9 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  729908:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  72990c:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  729911:	74 21                	je     729934 <_ZN17KSpecialAttribute18DamageLifeDirectlyEiP4KNpci@@Base+0x180>
  729913:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  729917:	48 89 c7             	mov    rdi,rax
  72991a:	e8 ab 05 d9 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  72991f:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  729923:	8b 92 78 18 00 00    	mov    edx,DWORD PTR [rdx+0x1878]
  729929:	39 d0                	cmp    eax,edx
  72992b:	75 07                	jne    729934 <_ZN17KSpecialAttribute18DamageLifeDirectlyEiP4KNpci@@Base+0x180>
  72992d:	b8 01 00 00 00       	mov    eax,0x1
  729932:	eb 05                	jmp    729939 <_ZN17KSpecialAttribute18DamageLifeDirectlyEiP4KNpci@@Base+0x185>
  729934:	b8 00 00 00 00       	mov    eax,0x0
  729939:	84 c0                	test   al,al
  72993b:	74 44                	je     729981 <_ZN17KSpecialAttribute18DamageLifeDirectlyEiP4KNpci@@Base+0x1cd>
  72993d:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  729941:	8b 80 4c 18 00 00    	mov    eax,DWORD PTR [rax+0x184c]
  729947:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  72994b:	48 8d 9a 40 12 00 00 	lea    rbx,[rdx+0x1240]
  729952:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  729955:	b9 00 00 00 00       	mov    ecx,0x0
  72995a:	89 c6                	mov    esi,eax
  72995c:	48 89 df             	mov    rdi,rbx
  72995f:	e8 e2 70 eb ff       	call   5e0a46 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xaf178>
  729964:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  729968:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  72996c:	48 81 c2 f8 0e 00 00 	add    rdx,0xef8
  729973:	48 89 c6             	mov    rsi,rax
  729976:	48 89 d7             	mov    rdi,rdx
  729979:	e8 00 21 e6 ff       	call   58ba7e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x5a1b0>
  72997e:	eb 01                	jmp    729981 <_ZN17KSpecialAttribute18DamageLifeDirectlyEiP4KNpci@@Base+0x1cd>
  729980:	90                   	nop
  729981:	48 83 c4 48          	add    rsp,0x48
  729985:	5b                   	pop    rbx
  729986:	c9                   	leave
  729987:	c3                   	ret
