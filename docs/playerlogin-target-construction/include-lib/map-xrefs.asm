  8a3514:	55                   	push   rbp
  8a3515:	48 89 e5             	mov    rbp,rsp
  8a3518:	48 83 ec 20          	sub    rsp,0x20
  8a351c:	48 8b 05 45 83 5e 01 	mov    rax,QWORD PTR [rip+0x15e8345]        # 1e8b868 <Lua_mapFuncLib@@Base-0xfee678>
  8a3523:	48 89 c7             	mov    rdi,rax
  8a3526:	e8 c1 63 00 00       	call   8a98ec <_ZN12KGlobalValueD1Ev@@Base+0x63f8>
  8a352b:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  8a352f:	eb 52                	jmp    8a3583 <_ZN12KGlobalValueD1Ev@@Base+0x8f>
  8a3531:	48 8d 45 e0          	lea    rax,[rbp-0x20]
--
  8a3577:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  8a357b:	48 89 c7             	mov    rdi,rax
  8a357e:	e8 bf 63 00 00       	call   8a9942 <_ZN12KGlobalValueD1Ev@@Base+0x644e>
  8a3583:	48 8b 05 de 82 5e 01 	mov    rax,QWORD PTR [rip+0x15e82de]        # 1e8b868 <Lua_mapFuncLib@@Base-0xfee678>
  8a358a:	48 89 c7             	mov    rdi,rax
  8a358d:	e8 74 63 00 00       	call   8a9906 <_ZN12KGlobalValueD1Ev@@Base+0x6412>
  8a3592:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  8a3596:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
  8a359a:	48 8d 45 e0          	lea    rax,[rbp-0x20]
--
  8a35a4:	e8 77 63 00 00       	call   8a9920 <_ZN12KGlobalValueD1Ev@@Base+0x642c>
  8a35a9:	84 c0                	test   al,al
  8a35ab:	75 84                	jne    8a3531 <_ZN12KGlobalValueD1Ev@@Base+0x3d>
  8a35ad:	48 8b 05 b4 82 5e 01 	mov    rax,QWORD PTR [rip+0x15e82b4]        # 1e8b868 <Lua_mapFuncLib@@Base-0xfee678>
  8a35b4:	48 89 c7             	mov    rdi,rax
  8a35b7:	e8 c4 63 00 00       	call   8a9980 <_ZN12KGlobalValueD1Ev@@Base+0x648c>
  8a35bc:	b8 01 00 00 00       	mov    eax,0x1
  8a35c1:	c9                   	leave
  8a35c2:	c3                   	ret
--
  8a362b:	e8 98 8b ba ff       	call   44c1c8 <_ZNSsC1EPKcRKSaIcE@plt>
  8a3630:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  8a3634:	48 89 c6             	mov    rsi,rax
  8a3637:	48 8b 05 2a 82 5e 01 	mov    rax,QWORD PTR [rip+0x15e822a]        # 1e8b868 <Lua_mapFuncLib@@Base-0xfee678>
  8a363e:	48 89 c7             	mov    rdi,rax
  8a3641:	e8 54 63 00 00       	call   8a999a <_ZN12KGlobalValueD1Ev@@Base+0x64a6>
  8a3646:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  8a364a:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  8a364e:	48 89 c7             	mov    rdi,rax
--
  8a3690:	48 8d 45 cf          	lea    rax,[rbp-0x31]
  8a3694:	48 89 c7             	mov    rdi,rax
  8a3697:	e8 3c 8c ba ff       	call   44c2d8 <_ZNSaIcED1Ev@plt>
  8a369c:	48 8b 05 c5 81 5e 01 	mov    rax,QWORD PTR [rip+0x15e81c5]        # 1e8b868 <Lua_mapFuncLib@@Base-0xfee678>
  8a36a3:	48 89 c7             	mov    rdi,rax
  8a36a6:	e8 5b 62 00 00       	call   8a9906 <_ZN12KGlobalValueD1Ev@@Base+0x6412>
  8a36ab:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  8a36af:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  8a36b3:	48 8d 45 b0          	lea    rax,[rbp-0x50]
--
  8a3710:	e8 b3 8a ba ff       	call   44c1c8 <_ZNSsC1EPKcRKSaIcE@plt>
  8a3715:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  8a3719:	48 89 c6             	mov    rsi,rax
  8a371c:	48 8b 05 45 81 5e 01 	mov    rax,QWORD PTR [rip+0x15e8145]        # 1e8b868 <Lua_mapFuncLib@@Base-0xfee678>
  8a3723:	48 89 c7             	mov    rdi,rax
  8a3726:	e8 af 62 00 00       	call   8a99da <_ZN12KGlobalValueD1Ev@@Base+0x64e6>
  8a372b:	48 89 da             	mov    rdx,rbx
  8a372e:	48 89 10             	mov    QWORD PTR [rax],rdx
  8a3731:	48 8d 45 e0          	lea    rax,[rbp-0x20]
--
  8a37e3:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  8a37e6:	84 c0                	test   al,al
  8a37e8:	0f 84 6b 01 00 00    	je     8a3959 <_ZN12KGlobalValueD1Ev@@Base+0x465>
  8a37ee:	48 8b 05 73 80 5e 01 	mov    rax,QWORD PTR [rip+0x15e8073]        # 1e8b868 <Lua_mapFuncLib@@Base-0xfee678>
  8a37f5:	48 89 c7             	mov    rdi,rax
  8a37f8:	e8 09 61 00 00       	call   8a9906 <_ZN12KGlobalValueD1Ev@@Base+0x6412>
  8a37fd:	48 89 45 a0          	mov    QWORD PTR [rbp-0x60],rax
  8a3801:	48 8d 45 cf          	lea    rax,[rbp-0x31]
  8a3805:	48 89 c7             	mov    rdi,rax
--
  8a381f:	e8 a4 89 ba ff       	call   44c1c8 <_ZNSsC1EPKcRKSaIcE@plt>
  8a3824:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  8a3828:	48 89 c6             	mov    rsi,rax
  8a382b:	48 8b 05 36 80 5e 01 	mov    rax,QWORD PTR [rip+0x15e8036]        # 1e8b868 <Lua_mapFuncLib@@Base-0xfee678>
  8a3832:	48 89 c7             	mov    rdi,rax
  8a3835:	e8 60 61 00 00       	call   8a999a <_ZN12KGlobalValueD1Ev@@Base+0x64a6>
  8a383a:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  8a383e:	48 8d 55 a0          	lea    rdx,[rbp-0x60]
  8a3842:	48 8d 45 b0          	lea    rax,[rbp-0x50]
--
  8a38cb:	e8 f8 88 ba ff       	call   44c1c8 <_ZNSsC1EPKcRKSaIcE@plt>
  8a38d0:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  8a38d4:	48 89 c6             	mov    rsi,rax
  8a38d7:	48 8b 05 8a 7f 5e 01 	mov    rax,QWORD PTR [rip+0x15e7f8a]        # 1e8b868 <Lua_mapFuncLib@@Base-0xfee678>
  8a38de:	48 89 c7             	mov    rdi,rax
  8a38e1:	e8 f4 60 00 00       	call   8a99da <_ZN12KGlobalValueD1Ev@@Base+0x64e6>
  8a38e6:	48 8b 00             	mov    rax,QWORD PTR [rax]
  8a38e9:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  8a38ed:	48 8d 45 d0          	lea    rax,[rbp-0x30]
--
  8a9784:	be 00 00 00 00       	mov    esi,0x0
  8a9789:	48 8d 3d f6 a2 ff ff 	lea    rdi,[rip+0xffffffffffffa2f6]        # 8a3a86 <_ZN12KGlobalValueD1Ev@@Base+0x592>
  8a9790:	e8 63 25 ba ff       	call   44bcf8 <__cxa_atexit@plt>
  8a9795:	48 8b 05 cc 20 5e 01 	mov    rax,QWORD PTR [rip+0x15e20cc]        # 1e8b868 <Lua_mapFuncLib@@Base-0xfee678>
  8a979c:	48 89 c7             	mov    rdi,rax
  8a979f:	e8 2e 01 00 00       	call   8a98d2 <_ZN12KGlobalValueD1Ev@@Base+0x63de>
  8a97a4:	48 8b 05 5d 33 5e 01 	mov    rax,QWORD PTR [rip+0x15e335d]        # 1e8cb08 <_ZNSt3mapISsP12KLua_FuncLibSt4lessISsESaISt4pairIKSsS1_EEED1Ev@@Base+0x15e1ce0>
  8a97ab:	48 8b 15 d6 3e 5e 01 	mov    rdx,QWORD PTR [rip+0x15e3ed6]        # 1e8d688 <_ZTV12SysAllocator@@Base+0x4408>
  8a97b2:	48 8b 0d af 20 5e 01 	mov    rcx,QWORD PTR [rip+0x15e20af]        # 1e8b868 <Lua_mapFuncLib@@Base-0xfee678>
  8a97b9:	48 89 ce             	mov    rsi,rcx
  8a97bc:	48 89 c7             	mov    rdi,rax
  8a97bf:	e8 34 25 ba ff       	call   44bcf8 <__cxa_atexit@plt>
  8a97c4:	eb 3c                	jmp    8a9802 <_ZN12KGlobalValueD1Ev@@Base+0x630e>
  8a97c6:	41 89 d5             	mov    r13d,edx
