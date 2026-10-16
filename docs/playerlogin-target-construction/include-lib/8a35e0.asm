
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000008a35e0 <_ZN12KGlobalValueD1Ev@@Base+0xec>:
  8a35e0:	55                   	push   rbp
  8a35e1:	48 89 e5             	mov    rbp,rsp
  8a35e4:	41 54                	push   r12
  8a35e6:	53                   	push   rbx
  8a35e7:	48 83 ec 60          	sub    rsp,0x60
  8a35eb:	48 89 7d a8          	mov    QWORD PTR [rbp-0x58],rdi
  8a35ef:	48 89 75 a0          	mov    QWORD PTR [rbp-0x60],rsi
  8a35f3:	89 55 9c             	mov    DWORD PTR [rbp-0x64],edx
  8a35f6:	48 83 7d a0 00       	cmp    QWORD PTR [rbp-0x60],0x0
  8a35fb:	74 06                	je     8a3603 <_ZN12KGlobalValueD1Ev@@Base+0x10f>
  8a35fd:	83 7d 9c 00          	cmp    DWORD PTR [rbp-0x64],0x0
  8a3601:	7f 0a                	jg     8a360d <_ZN12KGlobalValueD1Ev@@Base+0x119>
  8a3603:	b8 00 00 00 00       	mov    eax,0x0
  8a3608:	e9 7b 01 00 00       	jmp    8a3788 <_ZN12KGlobalValueD1Ev@@Base+0x294>
  8a360d:	48 8d 45 cf          	lea    rax,[rbp-0x31]
  8a3611:	48 89 c7             	mov    rdi,rax
  8a3614:	e8 4f 88 ba ff       	call   44be68 <_ZNSaIcEC1Ev@plt>
  8a3619:	48 8d 55 cf          	lea    rdx,[rbp-0x31]
  8a361d:	48 8b 4d a8          	mov    rcx,QWORD PTR [rbp-0x58]
  8a3621:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  8a3625:	48 89 ce             	mov    rsi,rcx
  8a3628:	48 89 c7             	mov    rdi,rax
  8a362b:	e8 98 8b ba ff       	call   44c1c8 <_ZNSsC1EPKcRKSaIcE@plt>
  8a3630:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  8a3634:	48 89 c6             	mov    rsi,rax
  8a3637:	48 8b 05 2a 82 5e 01 	mov    rax,QWORD PTR [rip+0x15e822a]        # 1e8b868 <Lua_mapFuncLib@@Base-0xfee678>
  8a363e:	48 89 c7             	mov    rdi,rax
  8a3641:	e8 54 63 00 00       	call   8a999a <_ZN12KGlobalValueD1Ev@@Base+0x64a6>
  8a3646:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  8a364a:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  8a364e:	48 89 c7             	mov    rdi,rax
  8a3651:	e8 52 8b ba ff       	call   44c1a8 <_ZNSsD1Ev@plt>
  8a3656:	eb 38                	jmp    8a3690 <_ZN12KGlobalValueD1Ev@@Base+0x19c>
  8a3658:	89 d3                	mov    ebx,edx
  8a365a:	49 89 c4             	mov    r12,rax
  8a365d:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  8a3661:	48 89 c7             	mov    rdi,rax
  8a3664:	e8 3f 8b ba ff       	call   44c1a8 <_ZNSsD1Ev@plt>
  8a3669:	4c 89 e0             	mov    rax,r12
  8a366c:	48 63 d3             	movsxd rdx,ebx
  8a366f:	eb 00                	jmp    8a3671 <_ZN12KGlobalValueD1Ev@@Base+0x17d>
  8a3671:	89 d3                	mov    ebx,edx
  8a3673:	49 89 c4             	mov    r12,rax
  8a3676:	48 8d 45 cf          	lea    rax,[rbp-0x31]
  8a367a:	48 89 c7             	mov    rdi,rax
  8a367d:	e8 56 8c ba ff       	call   44c2d8 <_ZNSaIcED1Ev@plt>
  8a3682:	4c 89 e0             	mov    rax,r12
  8a3685:	48 63 d3             	movsxd rdx,ebx
  8a3688:	48 89 c7             	mov    rdi,rax
  8a368b:	e8 98 81 ba ff       	call   44b828 <_Unwind_Resume@plt>
  8a3690:	48 8d 45 cf          	lea    rax,[rbp-0x31]
  8a3694:	48 89 c7             	mov    rdi,rax
  8a3697:	e8 3c 8c ba ff       	call   44c2d8 <_ZNSaIcED1Ev@plt>
  8a369c:	48 8b 05 c5 81 5e 01 	mov    rax,QWORD PTR [rip+0x15e81c5]        # 1e8b868 <Lua_mapFuncLib@@Base-0xfee678>
  8a36a3:	48 89 c7             	mov    rdi,rax
  8a36a6:	e8 5b 62 00 00       	call   8a9906 <_ZN12KGlobalValueD1Ev@@Base+0x6412>
  8a36ab:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  8a36af:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  8a36b3:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  8a36b7:	48 89 d6             	mov    rsi,rdx
  8a36ba:	48 89 c7             	mov    rdi,rax
  8a36bd:	e8 5e 62 00 00       	call   8a9920 <_ZN12KGlobalValueD1Ev@@Base+0x642c>
  8a36c2:	84 c0                	test   al,al
  8a36c4:	74 0a                	je     8a36d0 <_ZN12KGlobalValueD1Ev@@Base+0x1dc>
  8a36c6:	b8 00 00 00 00       	mov    eax,0x0
  8a36cb:	e9 b8 00 00 00       	jmp    8a3788 <_ZN12KGlobalValueD1Ev@@Base+0x294>
  8a36d0:	bf 10 00 00 00       	mov    edi,0x10
  8a36d5:	e8 26 19 ab 00       	call   1355000 <_Znam@@Base>
  8a36da:	48 89 c3             	mov    rbx,rax
  8a36dd:	8b 55 9c             	mov    edx,DWORD PTR [rbp-0x64]
  8a36e0:	48 89 d8             	mov    rax,rbx
  8a36e3:	48 8b 4d a0          	mov    rcx,QWORD PTR [rbp-0x60]
  8a36e7:	48 89 ce             	mov    rsi,rcx
  8a36ea:	48 89 c7             	mov    rdi,rax
  8a36ed:	e8 36 61 00 00       	call   8a9828 <_ZN12KGlobalValueD1Ev@@Base+0x6334>
  8a36f2:	48 8d 45 ef          	lea    rax,[rbp-0x11]
  8a36f6:	48 89 c7             	mov    rdi,rax
  8a36f9:	e8 6a 87 ba ff       	call   44be68 <_ZNSaIcEC1Ev@plt>
  8a36fe:	48 8d 55 ef          	lea    rdx,[rbp-0x11]
  8a3702:	48 8b 4d a8          	mov    rcx,QWORD PTR [rbp-0x58]
  8a3706:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  8a370a:	48 89 ce             	mov    rsi,rcx
  8a370d:	48 89 c7             	mov    rdi,rax
  8a3710:	e8 b3 8a ba ff       	call   44c1c8 <_ZNSsC1EPKcRKSaIcE@plt>
  8a3715:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  8a3719:	48 89 c6             	mov    rsi,rax
  8a371c:	48 8b 05 45 81 5e 01 	mov    rax,QWORD PTR [rip+0x15e8145]        # 1e8b868 <Lua_mapFuncLib@@Base-0xfee678>
  8a3723:	48 89 c7             	mov    rdi,rax
  8a3726:	e8 af 62 00 00       	call   8a99da <_ZN12KGlobalValueD1Ev@@Base+0x64e6>
  8a372b:	48 89 da             	mov    rdx,rbx
  8a372e:	48 89 10             	mov    QWORD PTR [rax],rdx
  8a3731:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  8a3735:	48 89 c7             	mov    rdi,rax
  8a3738:	e8 6b 8a ba ff       	call   44c1a8 <_ZNSsD1Ev@plt>
  8a373d:	eb 38                	jmp    8a3777 <_ZN12KGlobalValueD1Ev@@Base+0x283>
  8a373f:	89 d3                	mov    ebx,edx
  8a3741:	49 89 c4             	mov    r12,rax
  8a3744:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  8a3748:	48 89 c7             	mov    rdi,rax
  8a374b:	e8 58 8a ba ff       	call   44c1a8 <_ZNSsD1Ev@plt>
  8a3750:	4c 89 e0             	mov    rax,r12
  8a3753:	48 63 d3             	movsxd rdx,ebx
  8a3756:	eb 00                	jmp    8a3758 <_ZN12KGlobalValueD1Ev@@Base+0x264>
  8a3758:	89 d3                	mov    ebx,edx
  8a375a:	49 89 c4             	mov    r12,rax
  8a375d:	48 8d 45 ef          	lea    rax,[rbp-0x11]
  8a3761:	48 89 c7             	mov    rdi,rax
  8a3764:	e8 6f 8b ba ff       	call   44c2d8 <_ZNSaIcED1Ev@plt>
  8a3769:	4c 89 e0             	mov    rax,r12
  8a376c:	48 63 d3             	movsxd rdx,ebx
  8a376f:	48 89 c7             	mov    rdi,rax
  8a3772:	e8 b1 80 ba ff       	call   44b828 <_Unwind_Resume@plt>
  8a3777:	48 8d 45 ef          	lea    rax,[rbp-0x11]
  8a377b:	48 89 c7             	mov    rdi,rax
  8a377e:	e8 55 8b ba ff       	call   44c2d8 <_ZNSaIcED1Ev@plt>
  8a3783:	b8 01 00 00 00       	mov    eax,0x1
  8a3788:	48 83 c4 60          	add    rsp,0x60
  8a378c:	5b                   	pop    rbx
  8a378d:	41 5c                	pop    r12
  8a378f:	c9                   	leave
  8a3790:	c3                   	ret
