
<STATIC_INPUT_ROOT>/static/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006db5c2:
  6db5c2:	55                   	push   rbp
  6db5c3:	48 89 e5             	mov    rbp,rsp
  6db5c6:	41 54                	push   r12
  6db5c8:	53                   	push   rbx
  6db5c9:	48 81 ec 40 01 00 00 	sub    rsp,0x140
  6db5d0:	48 89 bd c8 fe ff ff 	mov    QWORD PTR [rbp-0x138],rdi
  6db5d7:	48 89 b5 c0 fe ff ff 	mov    QWORD PTR [rbp-0x140],rsi
  6db5de:	89 95 bc fe ff ff    	mov    DWORD PTR [rbp-0x144],edx
  6db5e4:	8b 95 bc fe ff ff    	mov    edx,DWORD PTR [rbp-0x144]
  6db5ea:	48 8d 45 90          	lea    rax,[rbp-0x70]
  6db5ee:	48 8d 35 76 44 cf 00 	lea    rsi,[rip+0xcf4476]        # 13cfa6b
  6db5f5:	48 89 c7             	mov    rdi,rax
  6db5f8:	b8 00 00 00 00       	mov    eax,0x0
  6db5fd:	e8 b6 09 d7 ff       	call   44bfb8
  6db602:	48 8b 85 c0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x140]
  6db609:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6db60c:	48 83 c0 48          	add    rax,0x48
  6db610:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6db613:	48 8d 8d 20 ff ff ff 	lea    rcx,[rbp-0xe0]
  6db61a:	48 8d 55 90          	lea    rdx,[rbp-0x70]
  6db61e:	48 8b 9d c0 fe ff ff 	mov    rbx,QWORD PTR [rbp-0x140]
  6db625:	41 b9 50 00 00 00    	mov    r9d,0x50
  6db62b:	49 89 c8             	mov    r8,rcx
  6db62e:	48 8d 0d fb 43 cf 00 	lea    rcx,[rip+0xcf43fb]        # 13cfa30
  6db635:	48 8d 35 32 44 cf 00 	lea    rsi,[rip+0xcf4432]        # 13cfa6e
  6db63c:	48 89 df             	mov    rdi,rbx
  6db63f:	ff d0                	call   rax
  6db641:	48 8d 95 20 ff ff ff 	lea    rdx,[rbp-0xe0]
  6db648:	48 8d 85 d0 fe ff ff 	lea    rax,[rbp-0x130]
  6db64f:	48 8d 35 70 44 cf 00 	lea    rsi,[rip+0xcf4470]        # 13cfac6
  6db656:	48 89 c7             	mov    rdi,rax
  6db659:	b8 00 00 00 00       	mov    eax,0x0
  6db65e:	e8 55 09 d7 ff       	call   44bfb8
  6db663:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  6db667:	48 89 c7             	mov    rdi,rax
  6db66a:	e8 63 02 d8 ff       	call   45b8d2
  6db66f:	48 8d 85 d0 fe ff ff 	lea    rax,[rbp-0x130]
  6db676:	ba 00 00 00 00       	mov    edx,0x0
  6db67b:	be 00 00 00 00       	mov    esi,0x0
  6db680:	48 89 c7             	mov    rdi,rax
  6db683:	e8 a0 b4 87 00       	call   f56b28
  6db688:	48 89 c2             	mov    rdx,rax
  6db68b:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  6db68f:	48 89 d6             	mov    rsi,rdx
  6db692:	48 89 c7             	mov    rdi,rax
  6db695:	e8 68 02 d8 ff       	call   45b902
  6db69a:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  6db69e:	48 89 c7             	mov    rdi,rax
  6db6a1:	e8 8c 02 d8 ff       	call   45b932
  6db6a6:	83 f0 01             	xor    eax,0x1
  6db6a9:	84 c0                	test   al,al
  6db6ab:	74 31                	je     6db6de
  6db6ad:	48 8d 85 d0 fe ff ff 	lea    rax,[rbp-0x130]
  6db6b4:	48 89 c1             	mov    rcx,rax
  6db6b7:	48 8d 15 c6 5d cf 00 	lea    rdx,[rip+0xcf5dc6]        # 13d1484
  6db6be:	48 8d 35 c1 43 cf 00 	lea    rsi,[rip+0xcf43c1]        # 13cfa86
  6db6c5:	bf 03 00 00 00       	mov    edi,0x3
  6db6ca:	b8 00 00 00 00       	mov    eax,0x0
  6db6cf:	e8 c8 4b 88 00       	call   f6029c
  6db6d4:	bb 00 00 00 00       	mov    ebx,0x0
  6db6d9:	e9 b3 09 00 00       	jmp    6dc091
  6db6de:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  6db6e2:	48 89 c7             	mov    rdi,rax
  6db6e5:	e8 60 02 d8 ff       	call   45b94a
  6db6ea:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6db6ed:	48 83 c2 50          	add    rdx,0x50
  6db6f1:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  6db6f4:	48 8b 95 c8 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x138]
  6db6fb:	48 81 c2 d4 0a 00 00 	add    rdx,0xad4
  6db702:	49 89 d0             	mov    r8,rdx
  6db705:	b9 00 00 00 00       	mov    ecx,0x0
  6db70a:	48 8d 15 c2 43 cf 00 	lea    rdx,[rip+0xcf43c2]        # 13cfad3
  6db711:	48 8d 35 c4 43 cf 00 	lea    rsi,[rip+0xcf43c4]        # 13cfadc
  6db718:	48 89 c7             	mov    rdi,rax
  6db71b:	ff d3                	call   rbx
  6db71d:	48 8b 85 c8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x138]
  6db724:	8b 80 d4 0a 00 00    	mov    eax,DWORD PTR [rax+0xad4]
  6db72a:	85 c0                	test   eax,eax
  6db72c:	75 0a                	jne    6db738
  6db72e:	bb 01 00 00 00       	mov    ebx,0x1
  6db733:	e9 59 09 00 00       	jmp    6dc091
  6db738:	48 8b 85 c8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x138]
  6db73f:	8b 80 d4 0a 00 00    	mov    eax,DWORD PTR [rax+0xad4]
  6db745:	48 63 d0             	movsxd rdx,eax
  6db748:	48 89 d0             	mov    rax,rdx
  6db74b:	48 c1 e0 02          	shl    rax,0x2
  6db74f:	48 01 d0             	add    rax,rdx
  6db752:	48 01 c0             	add    rax,rax
  6db755:	48 01 d0             	add    rax,rdx
  6db758:	48 c1 e0 02          	shl    rax,0x2
  6db75c:	48 89 c7             	mov    rdi,rax
  6db75f:	e8 9c 98 c7 00       	call   1355000
  6db764:	48 89 c2             	mov    rdx,rax
  6db767:	48 8b 85 c8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x138]
  6db76e:	48 89 90 e0 0a 00 00 	mov    QWORD PTR [rax+0xae0],rdx
  6db775:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  6db77c:	e9 d3 01 00 00       	jmp    6db954
  6db781:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  6db784:	48 8d 85 70 ff ff ff 	lea    rax,[rbp-0x90]
  6db78b:	48 8d 35 4f 43 cf 00 	lea    rsi,[rip+0xcf434f]        # 13cfae1
  6db792:	48 89 c7             	mov    rdi,rax
  6db795:	b8 00 00 00 00       	mov    eax,0x0
  6db79a:	e8 19 08 d7 ff       	call   44bfb8
  6db79f:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  6db7a3:	48 89 c7             	mov    rdi,rax
  6db7a6:	e8 9f 01 d8 ff       	call   45b94a
  6db7ab:	48 89 c3             	mov    rbx,rax
  6db7ae:	48 8b 03             	mov    rax,QWORD PTR [rbx]
  6db7b1:	48 83 c0 48          	add    rax,0x48
  6db7b5:	4c 8b 10             	mov    r10,QWORD PTR [rax]
  6db7b8:	48 8b 85 c8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x138]
  6db7bf:	48 8b 88 e0 0a 00 00 	mov    rcx,QWORD PTR [rax+0xae0]
  6db7c6:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  6db7c9:	48 63 d0             	movsxd rdx,eax
  6db7cc:	48 89 d0             	mov    rax,rdx
  6db7cf:	48 c1 e0 02          	shl    rax,0x2
  6db7d3:	48 01 d0             	add    rax,rdx
  6db7d6:	48 01 c0             	add    rax,rax
  6db7d9:	48 01 d0             	add    rax,rdx
  6db7dc:	48 c1 e0 02          	shl    rax,0x2
  6db7e0:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6db7e4:	48 89 c2             	mov    rdx,rax
  6db7e7:	48 8d 85 70 ff ff ff 	lea    rax,[rbp-0x90]
  6db7ee:	41 b9 20 00 00 00    	mov    r9d,0x20
  6db7f4:	49 89 d0             	mov    r8,rdx
  6db7f7:	48 8d 0d 32 42 cf 00 	lea    rcx,[rip+0xcf4232]        # 13cfa30
  6db7fe:	48 8d 15 e6 42 cf 00 	lea    rdx,[rip+0xcf42e6]        # 13cfaeb
  6db805:	48 89 c6             	mov    rsi,rax
  6db808:	48 89 df             	mov    rdi,rbx
  6db80b:	41 ff d2             	call   r10
  6db80e:	48 8b 85 c8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x138]
  6db815:	48 8b 88 e0 0a 00 00 	mov    rcx,QWORD PTR [rax+0xae0]
  6db81c:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  6db81f:	48 63 d0             	movsxd rdx,eax
  6db822:	48 89 d0             	mov    rax,rdx
  6db825:	48 c1 e0 02          	shl    rax,0x2
  6db829:	48 01 d0             	add    rax,rdx
  6db82c:	48 01 c0             	add    rax,rax
  6db82f:	48 01 d0             	add    rax,rdx
  6db832:	48 c1 e0 02          	shl    rax,0x2
  6db836:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6db83a:	ba 20 00 00 00       	mov    edx,0x20
  6db83f:	48 89 c6             	mov    rsi,rax
  6db842:	48 8b 05 7f 2c 7b 01 	mov    rax,QWORD PTR [rip+0x17b2c7f]        # 1e8e4c8
  6db849:	48 8d 78 28          	lea    rdi,[rax+0x28]
  6db84d:	e8 d0 2b df ff       	call   4ce422
  6db852:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  6db856:	48 89 c7             	mov    rdi,rax
  6db859:	e8 ec 00 d8 ff       	call   45b94a
  6db85e:	48 89 c3             	mov    rbx,rax
  6db861:	48 8b 03             	mov    rax,QWORD PTR [rbx]
  6db864:	48 83 c0 60          	add    rax,0x60
  6db868:	4c 8b 08             	mov    r9,QWORD PTR [rax]
  6db86b:	48 8b 85 c8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x138]
  6db872:	48 8b 88 e0 0a 00 00 	mov    rcx,QWORD PTR [rax+0xae0]
  6db879:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  6db87c:	48 63 d0             	movsxd rdx,eax
  6db87f:	48 89 d0             	mov    rax,rdx
  6db882:	48 c1 e0 02          	shl    rax,0x2
  6db886:	48 01 d0             	add    rax,rdx
  6db889:	48 01 c0             	add    rax,rax
  6db88c:	48 01 d0             	add    rax,rdx
  6db88f:	48 c1 e0 02          	shl    rax,0x2
  6db893:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6db897:	48 8d 70 20          	lea    rsi,[rax+0x20]
  6db89b:	48 8b 85 c8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x138]
  6db8a2:	48 8b 88 e0 0a 00 00 	mov    rcx,QWORD PTR [rax+0xae0]
  6db8a9:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  6db8ac:	48 63 d0             	movsxd rdx,eax
  6db8af:	48 89 d0             	mov    rax,rdx
  6db8b2:	48 c1 e0 02          	shl    rax,0x2
  6db8b6:	48 01 d0             	add    rax,rdx
  6db8b9:	48 01 c0             	add    rax,rax
  6db8bc:	48 01 d0             	add    rax,rdx
  6db8bf:	48 c1 e0 02          	shl    rax,0x2
  6db8c3:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6db8c7:	48 8d 50 24          	lea    rdx,[rax+0x24]
  6db8cb:	48 8d 85 70 ff ff ff 	lea    rax,[rbp-0x90]
  6db8d2:	49 89 f0             	mov    r8,rsi
  6db8d5:	48 89 d1             	mov    rcx,rdx
  6db8d8:	48 8d 15 11 42 cf 00 	lea    rdx,[rip+0xcf4211]        # 13cfaf0
  6db8df:	48 89 c6             	mov    rsi,rax
  6db8e2:	48 89 df             	mov    rdi,rbx
  6db8e5:	41 ff d1             	call   r9
  6db8e8:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  6db8ec:	48 89 c7             	mov    rdi,rax
  6db8ef:	e8 56 00 d8 ff       	call   45b94a
  6db8f4:	48 89 c3             	mov    rbx,rax
  6db8f7:	48 8b 03             	mov    rax,QWORD PTR [rbx]
  6db8fa:	48 83 c0 50          	add    rax,0x50
  6db8fe:	4c 8b 08             	mov    r9,QWORD PTR [rax]
  6db901:	48 8b 85 c8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x138]
  6db908:	48 8b 88 e0 0a 00 00 	mov    rcx,QWORD PTR [rax+0xae0]
  6db90f:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  6db912:	48 63 d0             	movsxd rdx,eax
  6db915:	48 89 d0             	mov    rax,rdx
  6db918:	48 c1 e0 02          	shl    rax,0x2
  6db91c:	48 01 d0             	add    rax,rdx
  6db91f:	48 01 c0             	add    rax,rax
  6db922:	48 01 d0             	add    rax,rdx
  6db925:	48 c1 e0 02          	shl    rax,0x2
  6db929:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6db92d:	48 8d 50 28          	lea    rdx,[rax+0x28]
  6db931:	48 8d 85 70 ff ff ff 	lea    rax,[rbp-0x90]
  6db938:	49 89 d0             	mov    r8,rdx
  6db93b:	b9 00 00 00 00       	mov    ecx,0x0
  6db940:	48 8d 15 af 41 cf 00 	lea    rdx,[rip+0xcf41af]        # 13cfaf6
  6db947:	48 89 c6             	mov    rsi,rax
  6db94a:	48 89 df             	mov    rdi,rbx
  6db94d:	41 ff d1             	call   r9
  6db950:	83 45 e4 01          	add    DWORD PTR [rbp-0x1c],0x1
  6db954:	48 8b 85 c8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x138]
  6db95b:	8b 80 d4 0a 00 00    	mov    eax,DWORD PTR [rax+0xad4]
  6db961:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  6db964:	0f 9f c0             	setg   al
  6db967:	84 c0                	test   al,al
  6db969:	0f 85 12 fe ff ff    	jne    6db781
  6db96f:	48 8d 95 20 ff ff ff 	lea    rdx,[rbp-0xe0]
  6db976:	48 8d 85 d0 fe ff ff 	lea    rax,[rbp-0x130]
  6db97d:	48 8d 35 79 41 cf 00 	lea    rsi,[rip+0xcf4179]        # 13cfafd
  6db984:	48 89 c7             	mov    rdi,rax
  6db987:	b8 00 00 00 00       	mov    eax,0x0
  6db98c:	e8 27 06 d7 ff       	call   44bfb8
  6db991:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  6db995:	48 89 c7             	mov    rdi,rax
  6db998:	e8 01 cd ff ff       	call   6d869e
  6db99d:	48 8d 85 d0 fe ff ff 	lea    rax,[rbp-0x130]
  6db9a4:	ba 00 00 00 00       	mov    edx,0x0
  6db9a9:	be 00 00 00 00       	mov    esi,0x0
  6db9ae:	48 89 c7             	mov    rdi,rax
  6db9b1:	e8 d1 a0 87 00       	call   f55a87
  6db9b6:	48 89 c2             	mov    rdx,rax
  6db9b9:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  6db9bd:	48 89 d6             	mov    rsi,rdx
  6db9c0:	48 89 c7             	mov    rdi,rax
  6db9c3:	e8 06 cd ff ff       	call   6d86ce
  6db9c8:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  6db9cc:	48 89 c7             	mov    rdi,rax
  6db9cf:	e8 f2 90 00 00       	call   6e4ac6
  6db9d4:	83 f0 01             	xor    eax,0x1
  6db9d7:	84 c0                	test   al,al
  6db9d9:	74 31                	je     6dba0c
  6db9db:	48 8d 85 d0 fe ff ff 	lea    rax,[rbp-0x130]
  6db9e2:	48 89 c1             	mov    rcx,rax
  6db9e5:	48 8d 15 98 5a cf 00 	lea    rdx,[rip+0xcf5a98]        # 13d1484
  6db9ec:	48 8d 35 93 40 cf 00 	lea    rsi,[rip+0xcf4093]        # 13cfa86
  6db9f3:	bf 03 00 00 00       	mov    edi,0x3
  6db9f8:	b8 00 00 00 00       	mov    eax,0x0
  6db9fd:	e8 9a 48 88 00       	call   f6029c
  6dba02:	bb 00 00 00 00       	mov    ebx,0x0
  6dba07:	e9 58 06 00 00       	jmp    6dc064
  6dba0c:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  6dba10:	48 89 c7             	mov    rdi,rax
  6dba13:	e8 e6 cc ff ff       	call   6d86fe
  6dba18:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6dba1b:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  6dba1e:	48 8d 5d b0          	lea    rbx,[rbp-0x50]
  6dba22:	ba 0c 00 00 00       	mov    edx,0xc
  6dba27:	48 89 de             	mov    rsi,rbx
  6dba2a:	48 89 c7             	mov    rdi,rax
  6dba2d:	ff d1                	call   rcx
  6dba2f:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  6dba32:	83 7d e0 0b          	cmp    DWORD PTR [rbp-0x20],0xb
  6dba36:	77 31                	ja     6dba69
  6dba38:	48 8d 85 d0 fe ff ff 	lea    rax,[rbp-0x130]
  6dba3f:	48 89 c1             	mov    rcx,rax
  6dba42:	48 8d 15 3b 5a cf 00 	lea    rdx,[rip+0xcf5a3b]        # 13d1484
  6dba49:	48 8d 35 bf 40 cf 00 	lea    rsi,[rip+0xcf40bf]        # 13cfb0f
  6dba50:	bf 03 00 00 00       	mov    edi,0x3
  6dba55:	b8 00 00 00 00       	mov    eax,0x0
  6dba5a:	e8 3d 48 88 00       	call   f6029c
  6dba5f:	bb 00 00 00 00       	mov    ebx,0x0
  6dba64:	e9 fb 05 00 00       	jmp    6dc064
  6dba69:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  6dba6c:	89 c2                	mov    edx,eax
  6dba6e:	48 8b 85 c8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x138]
  6dba75:	89 90 d8 0a 00 00    	mov    DWORD PTR [rax+0xad8],edx
  6dba7b:	48 8b 85 c8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x138]
  6dba82:	8b 80 d8 0a 00 00    	mov    eax,DWORD PTR [rax+0xad8]
  6dba88:	48 63 d0             	movsxd rdx,eax
  6dba8b:	48 89 d0             	mov    rax,rdx
  6dba8e:	48 c1 e0 02          	shl    rax,0x2
  6dba92:	48 01 d0             	add    rax,rdx
  6dba95:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  6dba9c:	00 
  6dba9d:	48 01 d0             	add    rax,rdx
  6dbaa0:	48 c1 e0 03          	shl    rax,0x3
  6dbaa4:	48 89 c7             	mov    rdi,rax
  6dbaa7:	e8 54 95 c7 00       	call   1355000
  6dbaac:	48 89 c2             	mov    rdx,rax
  6dbaaf:	48 8b 85 c8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x138]
  6dbab6:	48 89 90 e8 0a 00 00 	mov    QWORD PTR [rax+0xae8],rdx
  6dbabd:	48 8b 85 c8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x138]
  6dbac4:	8b 80 d8 0a 00 00    	mov    eax,DWORD PTR [rax+0xad8]
  6dbaca:	48 98                	cdqe
  6dbacc:	48 c1 e0 03          	shl    rax,0x3
  6dbad0:	48 89 c7             	mov    rdi,rax
  6dbad3:	e8 28 95 c7 00       	call   1355000
  6dbad8:	48 89 c2             	mov    rdx,rax
  6dbadb:	48 8b 85 c8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x138]
  6dbae2:	48 89 90 f0 0a 00 00 	mov    QWORD PTR [rax+0xaf0],rdx
  6dbae9:	48 8b 85 c8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x138]
  6dbaf0:	8b 80 d8 0a 00 00    	mov    eax,DWORD PTR [rax+0xad8]
  6dbaf6:	48 98                	cdqe
  6dbaf8:	48 c1 e0 03          	shl    rax,0x3
  6dbafc:	48 89 c7             	mov    rdi,rax
  6dbaff:	e8 fc 94 c7 00       	call   1355000
  6dbb04:	48 89 c2             	mov    rdx,rax
  6dbb07:	48 8b 85 c8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x138]
  6dbb0e:	48 89 90 f8 0a 00 00 	mov    QWORD PTR [rax+0xaf8],rdx
  6dbb15:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  6dbb1c:	e9 fc 04 00 00       	jmp    6dc01d
  6dbb21:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  6dbb25:	48 89 c7             	mov    rdi,rax
  6dbb28:	e8 d1 cb ff ff       	call   6d86fe
  6dbb2d:	48 89 c1             	mov    rcx,rax
  6dbb30:	48 8b 01             	mov    rax,QWORD PTR [rcx]
  6dbb33:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  6dbb36:	48 8b 85 c8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x138]
  6dbb3d:	48 8b b0 e8 0a 00 00 	mov    rsi,QWORD PTR [rax+0xae8]
  6dbb44:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  6dbb47:	48 63 d0             	movsxd rdx,eax
  6dbb4a:	48 89 d0             	mov    rax,rdx
  6dbb4d:	48 c1 e0 02          	shl    rax,0x2
  6dbb51:	48 01 d0             	add    rax,rdx
  6dbb54:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  6dbb5b:	00 
  6dbb5c:	48 01 d0             	add    rax,rdx
  6dbb5f:	48 c1 e0 03          	shl    rax,0x3
  6dbb63:	48 8d 04 06          	lea    rax,[rsi+rax*1]
  6dbb67:	ba 48 00 00 00       	mov    edx,0x48
  6dbb6c:	48 89 c6             	mov    rsi,rax
  6dbb6f:	48 89 cf             	mov    rdi,rcx
  6dbb72:	ff d3                	call   rbx
  6dbb74:	48 8b 85 c8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x138]
  6dbb7b:	48 8b 88 e8 0a 00 00 	mov    rcx,QWORD PTR [rax+0xae8]
  6dbb82:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  6dbb85:	48 63 d0             	movsxd rdx,eax
  6dbb88:	48 89 d0             	mov    rax,rdx
  6dbb8b:	48 c1 e0 02          	shl    rax,0x2
  6dbb8f:	48 01 d0             	add    rax,rdx
  6dbb92:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  6dbb99:	00 
  6dbb9a:	48 01 d0             	add    rax,rdx
  6dbb9d:	48 c1 e0 03          	shl    rax,0x3
  6dbba1:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6dbba5:	0f b7 40 46          	movzx  eax,WORD PTR [rax+0x46]
  6dbba9:	66 83 f8 7f          	cmp    ax,0x7f
  6dbbad:	0f 87 89 01 00 00    	ja     6dbd3c
  6dbbb3:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  6dbbb7:	48 89 c7             	mov    rdi,rax
  6dbbba:	e8 3f cb ff ff       	call   6d86fe
  6dbbbf:	48 89 c1             	mov    rcx,rax
  6dbbc2:	48 8b 01             	mov    rax,QWORD PTR [rcx]
  6dbbc5:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  6dbbc8:	48 8b 85 c8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x138]
  6dbbcf:	48 8b b0 e8 0a 00 00 	mov    rsi,QWORD PTR [rax+0xae8]
  6dbbd6:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  6dbbd9:	48 63 d0             	movsxd rdx,eax
  6dbbdc:	48 89 d0             	mov    rax,rdx
  6dbbdf:	48 c1 e0 02          	shl    rax,0x2
  6dbbe3:	48 01 d0             	add    rax,rdx
  6dbbe6:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  6dbbed:	00 
  6dbbee:	48 01 d0             	add    rax,rdx
  6dbbf1:	48 c1 e0 03          	shl    rax,0x3
  6dbbf5:	48 8d 04 06          	lea    rax,[rsi+rax*1]
  6dbbf9:	0f b7 40 46          	movzx  eax,WORD PTR [rax+0x46]
  6dbbfd:	0f b7 f0             	movzx  esi,ax
  6dbc00:	48 8b 85 c8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x138]
  6dbc07:	48 8b b8 e8 0a 00 00 	mov    rdi,QWORD PTR [rax+0xae8]
  6dbc0e:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  6dbc11:	48 63 d0             	movsxd rdx,eax
  6dbc14:	48 89 d0             	mov    rax,rdx
  6dbc17:	48 c1 e0 02          	shl    rax,0x2
  6dbc1b:	48 01 d0             	add    rax,rdx
  6dbc1e:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  6dbc25:	00 
  6dbc26:	48 01 d0             	add    rax,rdx
  6dbc29:	48 c1 e0 03          	shl    rax,0x3
  6dbc2d:	48 8d 04 07          	lea    rax,[rdi+rax*1]
  6dbc31:	48 83 c0 48          	add    rax,0x48
  6dbc35:	89 f2                	mov    edx,esi
  6dbc37:	48 89 c6             	mov    rsi,rax
  6dbc3a:	48 89 cf             	mov    rdi,rcx
  6dbc3d:	ff d3                	call   rbx
  6dbc3f:	48 8b 85 c8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x138]
  6dbc46:	48 8b 88 e8 0a 00 00 	mov    rcx,QWORD PTR [rax+0xae8]
  6dbc4d:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  6dbc50:	48 63 d0             	movsxd rdx,eax
  6dbc53:	48 89 d0             	mov    rax,rdx
  6dbc56:	48 c1 e0 02          	shl    rax,0x2
  6dbc5a:	48 01 d0             	add    rax,rdx
  6dbc5d:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  6dbc64:	00 
  6dbc65:	48 01 d0             	add    rax,rdx
  6dbc68:	48 c1 e0 03          	shl    rax,0x3
  6dbc6c:	48 01 c1             	add    rcx,rax
  6dbc6f:	48 8b 85 c8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x138]
  6dbc76:	48 8b 98 e8 0a 00 00 	mov    rbx,QWORD PTR [rax+0xae8]
  6dbc7d:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  6dbc80:	48 63 d0             	movsxd rdx,eax
  6dbc83:	48 89 d0             	mov    rax,rdx
  6dbc86:	48 c1 e0 02          	shl    rax,0x2
  6dbc8a:	48 01 d0             	add    rax,rdx
  6dbc8d:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  6dbc94:	00 
  6dbc95:	48 01 d0             	add    rax,rdx
  6dbc98:	48 c1 e0 03          	shl    rax,0x3
  6dbc9c:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  6dbca0:	0f b7 40 46          	movzx  eax,WORD PTR [rax+0x46]
  6dbca4:	0f b7 c0             	movzx  eax,ax
  6dbca7:	48 98                	cdqe
  6dbca9:	c6 44 01 48 00       	mov    BYTE PTR [rcx+rax*1+0x48],0x0
  6dbcae:	48 8b 85 c8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x138]
  6dbcb5:	48 8b 88 e8 0a 00 00 	mov    rcx,QWORD PTR [rax+0xae8]
  6dbcbc:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  6dbcbf:	48 63 d0             	movsxd rdx,eax
  6dbcc2:	48 89 d0             	mov    rax,rdx
  6dbcc5:	48 c1 e0 02          	shl    rax,0x2
  6dbcc9:	48 01 d0             	add    rax,rdx
  6dbccc:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  6dbcd3:	00 
  6dbcd4:	48 01 d0             	add    rax,rdx
  6dbcd7:	48 c1 e0 03          	shl    rax,0x3
  6dbcdb:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6dbcdf:	48 83 c0 48          	add    rax,0x48
  6dbce3:	48 89 c6             	mov    rsi,rax
  6dbce6:	48 8b 05 b3 15 7b 01 	mov    rax,QWORD PTR [rip+0x17b15b3]        # 1e8d2a0
  6dbced:	48 89 c7             	mov    rdi,rax
  6dbcf0:	e8 57 a8 01 00       	call   6f654c
  6dbcf5:	85 c0                	test   eax,eax
  6dbcf7:	0f 94 c0             	sete   al
  6dbcfa:	84 c0                	test   al,al
  6dbcfc:	0f 84 cc 00 00 00    	je     6dbdce
  6dbd02:	48 8b 85 c8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x138]
  6dbd09:	48 8b 88 e8 0a 00 00 	mov    rcx,QWORD PTR [rax+0xae8]
  6dbd10:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  6dbd13:	48 63 d0             	movsxd rdx,eax
  6dbd16:	48 89 d0             	mov    rax,rdx
  6dbd19:	48 c1 e0 02          	shl    rax,0x2
  6dbd1d:	48 01 d0             	add    rax,rdx
  6dbd20:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  6dbd27:	00 
  6dbd28:	48 01 d0             	add    rax,rdx
  6dbd2b:	48 c1 e0 03          	shl    rax,0x3
  6dbd2f:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6dbd33:	c6 40 48 00          	mov    BYTE PTR [rax+0x48],0x0
  6dbd37:	e9 92 00 00 00       	jmp    6dbdce
  6dbd3c:	48 8b 85 c8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x138]
  6dbd43:	48 8b 88 e8 0a 00 00 	mov    rcx,QWORD PTR [rax+0xae8]
  6dbd4a:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  6dbd4d:	48 63 d0             	movsxd rdx,eax
  6dbd50:	48 89 d0             	mov    rax,rdx
  6dbd53:	48 c1 e0 02          	shl    rax,0x2
  6dbd57:	48 01 d0             	add    rax,rdx
  6dbd5a:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  6dbd61:	00 
  6dbd62:	48 01 d0             	add    rax,rdx
  6dbd65:	48 c1 e0 03          	shl    rax,0x3
  6dbd69:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6dbd6d:	c6 40 48 00          	mov    BYTE PTR [rax+0x48],0x0
  6dbd71:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  6dbd75:	48 89 c7             	mov    rdi,rax
  6dbd78:	e8 81 c9 ff ff       	call   6d86fe
  6dbd7d:	48 89 c1             	mov    rcx,rax
  6dbd80:	48 8b 01             	mov    rax,QWORD PTR [rcx]
  6dbd83:	48 83 c0 18          	add    rax,0x18
  6dbd87:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  6dbd8a:	48 8b 85 c8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x138]
  6dbd91:	48 8b b0 e8 0a 00 00 	mov    rsi,QWORD PTR [rax+0xae8]
  6dbd98:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  6dbd9b:	48 63 d0             	movsxd rdx,eax
  6dbd9e:	48 89 d0             	mov    rax,rdx
  6dbda1:	48 c1 e0 02          	shl    rax,0x2
  6dbda5:	48 01 d0             	add    rax,rdx
  6dbda8:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  6dbdaf:	00 
  6dbdb0:	48 01 d0             	add    rax,rdx
  6dbdb3:	48 c1 e0 03          	shl    rax,0x3
  6dbdb7:	48 8d 04 06          	lea    rax,[rsi+rax*1]
  6dbdbb:	0f b7 40 46          	movzx  eax,WORD PTR [rax+0x46]
  6dbdbf:	0f b7 c0             	movzx  eax,ax
  6dbdc2:	ba 01 00 00 00       	mov    edx,0x1
  6dbdc7:	89 c6                	mov    esi,eax
  6dbdc9:	48 89 cf             	mov    rdi,rcx
  6dbdcc:	ff d3                	call   rbx
  6dbdce:	48 8b 85 c8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x138]
  6dbdd5:	48 8b 80 f0 0a 00 00 	mov    rax,QWORD PTR [rax+0xaf0]
  6dbddc:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  6dbddf:	48 63 d2             	movsxd rdx,edx
  6dbde2:	48 c1 e2 03          	shl    rdx,0x3
  6dbde6:	48 8d 1c 10          	lea    rbx,[rax+rdx*1]
  6dbdea:	48 8b 85 c8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x138]
  6dbdf1:	48 8b 88 e8 0a 00 00 	mov    rcx,QWORD PTR [rax+0xae8]
  6dbdf8:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  6dbdfb:	48 63 d0             	movsxd rdx,eax
  6dbdfe:	48 89 d0             	mov    rax,rdx
  6dbe01:	48 c1 e0 02          	shl    rax,0x2
  6dbe05:	48 01 d0             	add    rax,rdx
  6dbe08:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  6dbe0f:	00 
  6dbe10:	48 01 d0             	add    rax,rdx
  6dbe13:	48 c1 e0 03          	shl    rax,0x3
  6dbe17:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6dbe1b:	0f b7 40 44          	movzx  eax,WORD PTR [rax+0x44]
  6dbe1f:	48 0f bf c0          	movsx  rax,ax
  6dbe23:	48 c1 e0 03          	shl    rax,0x3
  6dbe27:	48 89 c7             	mov    rdi,rax
  6dbe2a:	e8 d1 91 c7 00       	call   1355000
  6dbe2f:	48 89 03             	mov    QWORD PTR [rbx],rax
  6dbe32:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  6dbe36:	48 89 c7             	mov    rdi,rax
  6dbe39:	e8 c0 c8 ff ff       	call   6d86fe
  6dbe3e:	48 89 c1             	mov    rcx,rax
  6dbe41:	48 8b 01             	mov    rax,QWORD PTR [rcx]
  6dbe44:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  6dbe47:	48 8b 85 c8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x138]
  6dbe4e:	48 8b b0 e8 0a 00 00 	mov    rsi,QWORD PTR [rax+0xae8]
  6dbe55:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  6dbe58:	48 63 d0             	movsxd rdx,eax
  6dbe5b:	48 89 d0             	mov    rax,rdx
  6dbe5e:	48 c1 e0 02          	shl    rax,0x2
  6dbe62:	48 01 d0             	add    rax,rdx
  6dbe65:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  6dbe6c:	00 
  6dbe6d:	48 01 d0             	add    rax,rdx
  6dbe70:	48 c1 e0 03          	shl    rax,0x3
  6dbe74:	48 8d 04 06          	lea    rax,[rsi+rax*1]
  6dbe78:	0f b7 40 44          	movzx  eax,WORD PTR [rax+0x44]
  6dbe7c:	48 0f bf c0          	movsx  rax,ax
  6dbe80:	8d 14 c5 00 00 00 00 	lea    edx,[rax*8+0x0]
  6dbe87:	48 8b 85 c8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x138]
  6dbe8e:	48 8b 80 f0 0a 00 00 	mov    rax,QWORD PTR [rax+0xaf0]
  6dbe95:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  6dbe98:	48 63 f6             	movsxd rsi,esi
  6dbe9b:	48 c1 e6 03          	shl    rsi,0x3
  6dbe9f:	48 01 f0             	add    rax,rsi
  6dbea2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6dbea5:	48 89 c6             	mov    rsi,rax
  6dbea8:	48 89 cf             	mov    rdi,rcx
  6dbeab:	ff d3                	call   rbx
  6dbead:	48 8b 85 c8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x138]
  6dbeb4:	48 8b 80 f8 0a 00 00 	mov    rax,QWORD PTR [rax+0xaf8]
  6dbebb:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  6dbebe:	48 63 d2             	movsxd rdx,edx
  6dbec1:	48 c1 e2 03          	shl    rdx,0x3
  6dbec5:	48 8d 1c 10          	lea    rbx,[rax+rdx*1]
  6dbec9:	48 8b 85 c8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x138]
  6dbed0:	48 8b 88 e8 0a 00 00 	mov    rcx,QWORD PTR [rax+0xae8]
  6dbed7:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  6dbeda:	48 63 d0             	movsxd rdx,eax
  6dbedd:	48 89 d0             	mov    rax,rdx
  6dbee0:	48 c1 e0 02          	shl    rax,0x2
  6dbee4:	48 01 d0             	add    rax,rdx
  6dbee7:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  6dbeee:	00 
  6dbeef:	48 01 d0             	add    rax,rdx
  6dbef2:	48 c1 e0 03          	shl    rax,0x3
  6dbef6:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6dbefa:	0f b7 40 44          	movzx  eax,WORD PTR [rax+0x44]
  6dbefe:	48 0f bf c0          	movsx  rax,ax
  6dbf02:	48 c1 e0 02          	shl    rax,0x2
  6dbf06:	48 89 c7             	mov    rdi,rax
  6dbf09:	e8 f2 90 c7 00       	call   1355000
  6dbf0e:	48 89 03             	mov    QWORD PTR [rbx],rax
  6dbf11:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  6dbf18:	eb 35                	jmp    6dbf4f
  6dbf1a:	48 8b 85 c8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x138]
  6dbf21:	48 8b 80 f8 0a 00 00 	mov    rax,QWORD PTR [rax+0xaf8]
  6dbf28:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  6dbf2b:	48 63 d2             	movsxd rdx,edx
  6dbf2e:	48 c1 e2 03          	shl    rdx,0x3
  6dbf32:	48 01 d0             	add    rax,rdx
  6dbf35:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6dbf38:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  6dbf3b:	48 63 d2             	movsxd rdx,edx
  6dbf3e:	48 c1 e2 02          	shl    rdx,0x2
  6dbf42:	48 01 d0             	add    rax,rdx
  6dbf45:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  6dbf4b:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  6dbf4f:	48 8b 85 c8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x138]
  6dbf56:	48 8b 88 e8 0a 00 00 	mov    rcx,QWORD PTR [rax+0xae8]
  6dbf5d:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  6dbf60:	48 63 d0             	movsxd rdx,eax
  6dbf63:	48 89 d0             	mov    rax,rdx
  6dbf66:	48 c1 e0 02          	shl    rax,0x2
  6dbf6a:	48 01 d0             	add    rax,rdx
  6dbf6d:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  6dbf74:	00 
  6dbf75:	48 01 d0             	add    rax,rdx
  6dbf78:	48 c1 e0 03          	shl    rax,0x3
  6dbf7c:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6dbf80:	0f b7 40 44          	movzx  eax,WORD PTR [rax+0x44]
  6dbf84:	98                   	cwde
  6dbf85:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  6dbf88:	0f 9f c0             	setg   al
  6dbf8b:	84 c0                	test   al,al
  6dbf8d:	75 8b                	jne    6dbf1a
  6dbf8f:	48 8b 85 c8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x138]
  6dbf96:	48 8b 88 e8 0a 00 00 	mov    rcx,QWORD PTR [rax+0xae8]
  6dbf9d:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  6dbfa0:	48 63 d0             	movsxd rdx,eax
  6dbfa3:	48 89 d0             	mov    rax,rdx
  6dbfa6:	48 c1 e0 02          	shl    rax,0x2
  6dbfaa:	48 01 d0             	add    rax,rdx
  6dbfad:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  6dbfb4:	00 
  6dbfb5:	48 01 d0             	add    rax,rdx
  6dbfb8:	48 c1 e0 03          	shl    rax,0x3
  6dbfbc:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6dbfc0:	48 89 c3             	mov    rbx,rax
  6dbfc3:	48 8b 85 c8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x138]
  6dbfca:	48 8b 88 e8 0a 00 00 	mov    rcx,QWORD PTR [rax+0xae8]
  6dbfd1:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  6dbfd4:	48 63 d0             	movsxd rdx,eax
  6dbfd7:	48 89 d0             	mov    rax,rdx
  6dbfda:	48 c1 e0 02          	shl    rax,0x2
  6dbfde:	48 01 d0             	add    rax,rdx
  6dbfe1:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  6dbfe8:	00 
  6dbfe9:	48 01 d0             	add    rax,rdx
  6dbfec:	48 c1 e0 03          	shl    rax,0x3
  6dbff0:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6dbff4:	48 83 c0 20          	add    rax,0x20
  6dbff8:	41 b8 20 00 00 00    	mov    r8d,0x20
  6dbffe:	b9 20 00 00 00       	mov    ecx,0x20
  6dc003:	48 89 da             	mov    rdx,rbx
  6dc006:	48 89 c6             	mov    rsi,rax
  6dc009:	48 8b 05 b8 24 7b 01 	mov    rax,QWORD PTR [rip+0x17b24b8]        # 1e8e4c8
  6dc010:	48 8d 78 28          	lea    rdi,[rax+0x28]
  6dc014:	e8 3d 22 df ff       	call   4ce256
  6dc019:	83 45 e8 01          	add    DWORD PTR [rbp-0x18],0x1
  6dc01d:	48 8b 85 c8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x138]
  6dc024:	8b 80 d8 0a 00 00    	mov    eax,DWORD PTR [rax+0xad8]
  6dc02a:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  6dc02d:	0f 9f c0             	setg   al
  6dc030:	84 c0                	test   al,al
  6dc032:	0f 85 e9 fa ff ff    	jne    6dbb21
  6dc038:	48 8b 85 c8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x138]
  6dc03f:	48 89 c7             	mov    rdi,rax
  6dc042:	e8 65 00 00 00       	call   6dc0ac
  6dc047:	89 c3                	mov    ebx,eax
  6dc049:	eb 19                	jmp    6dc064
  6dc04b:	89 d3                	mov    ebx,edx
  6dc04d:	49 89 c4             	mov    r12,rax
  6dc050:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  6dc054:	48 89 c7             	mov    rdi,rax
  6dc057:	e8 58 c6 ff ff       	call   6d86b4
  6dc05c:	4c 89 e0             	mov    rax,r12
  6dc05f:	48 63 d3             	movsxd rdx,ebx
  6dc062:	eb 0e                	jmp    6dc072
  6dc064:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  6dc068:	48 89 c7             	mov    rdi,rax
  6dc06b:	e8 44 c6 ff ff       	call   6d86b4
  6dc070:	eb 1f                	jmp    6dc091
  6dc072:	89 d3                	mov    ebx,edx
  6dc074:	49 89 c4             	mov    r12,rax
  6dc077:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  6dc07b:	48 89 c7             	mov    rdi,rax
  6dc07e:	e8 65 f8 d7 ff       	call   45b8e8
  6dc083:	4c 89 e0             	mov    rax,r12
  6dc086:	48 63 d3             	movsxd rdx,ebx
  6dc089:	48 89 c7             	mov    rdi,rax
  6dc08c:	e8 97 f7 d6 ff       	call   44b828
  6dc091:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  6dc095:	48 89 c7             	mov    rdi,rax
  6dc098:	e8 4b f8 d7 ff       	call   45b8e8
  6dc09d:	89 d8                	mov    eax,ebx
  6dc09f:	48 81 c4 40 01 00 00 	add    rsp,0x140
  6dc0a6:	5b                   	pop    rbx
  6dc0a7:	41 5c                	pop    r12
  6dc0a9:	c9                   	leave
  6dc0aa:	c3                   	ret
  6dc0ab:	90                   	nop
