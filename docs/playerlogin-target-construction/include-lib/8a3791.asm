
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000008a3791 <_ZN12KGlobalValueD1Ev@@Base+0x29d>:
  8a3791:	55                   	push   rbp
  8a3792:	48 89 e5             	mov    rbp,rsp
  8a3795:	41 54                	push   r12
  8a3797:	53                   	push   rbx
  8a3798:	48 83 ec 60          	sub    rsp,0x60
  8a379c:	48 89 7d 98          	mov    QWORD PTR [rbp-0x68],rdi
  8a37a0:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  8a37a4:	48 89 c7             	mov    rdi,rax
  8a37a7:	e8 4b 15 6e 00       	call   f84cf7 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x33b3>
  8a37ac:	85 c0                	test   eax,eax
  8a37ae:	0f 9e c0             	setle  al
  8a37b1:	84 c0                	test   al,al
  8a37b3:	74 0a                	je     8a37bf <_ZN12KGlobalValueD1Ev@@Base+0x2cb>
  8a37b5:	b8 00 00 00 00       	mov    eax,0x0
  8a37ba:	e9 9f 01 00 00       	jmp    8a395e <_ZN12KGlobalValueD1Ev@@Base+0x46a>
  8a37bf:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  8a37c3:	be 01 00 00 00       	mov    esi,0x1
  8a37c8:	48 89 c7             	mov    rdi,rax
  8a37cb:	e8 2a 1f 6e 00       	call   f856fa <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3db6>
  8a37d0:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  8a37d4:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  8a37d9:	0f 84 7a 01 00 00    	je     8a3959 <_ZN12KGlobalValueD1Ev@@Base+0x465>
  8a37df:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  8a37e3:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  8a37e6:	84 c0                	test   al,al
  8a37e8:	0f 84 6b 01 00 00    	je     8a3959 <_ZN12KGlobalValueD1Ev@@Base+0x465>
  8a37ee:	48 8b 05 73 80 5e 01 	mov    rax,QWORD PTR [rip+0x15e8073]        # 1e8b868 <Lua_mapFuncLib@@Base-0xfee678>
  8a37f5:	48 89 c7             	mov    rdi,rax
  8a37f8:	e8 09 61 00 00       	call   8a9906 <_ZN12KGlobalValueD1Ev@@Base+0x6412>
  8a37fd:	48 89 45 a0          	mov    QWORD PTR [rbp-0x60],rax
  8a3801:	48 8d 45 cf          	lea    rax,[rbp-0x31]
  8a3805:	48 89 c7             	mov    rdi,rax
  8a3808:	e8 5b 86 ba ff       	call   44be68 <_ZNSaIcEC1Ev@plt>
  8a380d:	48 8d 55 cf          	lea    rdx,[rbp-0x31]
  8a3811:	48 8b 4d e0          	mov    rcx,QWORD PTR [rbp-0x20]
  8a3815:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  8a3819:	48 89 ce             	mov    rsi,rcx
  8a381c:	48 89 c7             	mov    rdi,rax
  8a381f:	e8 a4 89 ba ff       	call   44c1c8 <_ZNSsC1EPKcRKSaIcE@plt>
  8a3824:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  8a3828:	48 89 c6             	mov    rsi,rax
  8a382b:	48 8b 05 36 80 5e 01 	mov    rax,QWORD PTR [rip+0x15e8036]        # 1e8b868 <Lua_mapFuncLib@@Base-0xfee678>
  8a3832:	48 89 c7             	mov    rdi,rax
  8a3835:	e8 60 61 00 00       	call   8a999a <_ZN12KGlobalValueD1Ev@@Base+0x64a6>
  8a383a:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  8a383e:	48 8d 55 a0          	lea    rdx,[rbp-0x60]
  8a3842:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  8a3846:	48 89 d6             	mov    rsi,rdx
  8a3849:	48 89 c7             	mov    rdi,rax
  8a384c:	e8 cf 60 00 00       	call   8a9920 <_ZN12KGlobalValueD1Ev@@Base+0x642c>
  8a3851:	89 c3                	mov    ebx,eax
  8a3853:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  8a3857:	48 89 c7             	mov    rdi,rax
  8a385a:	e8 49 89 ba ff       	call   44c1a8 <_ZNSsD1Ev@plt>
  8a385f:	eb 38                	jmp    8a3899 <_ZN12KGlobalValueD1Ev@@Base+0x3a5>
  8a3861:	89 d3                	mov    ebx,edx
  8a3863:	49 89 c4             	mov    r12,rax
  8a3866:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  8a386a:	48 89 c7             	mov    rdi,rax
  8a386d:	e8 36 89 ba ff       	call   44c1a8 <_ZNSsD1Ev@plt>
  8a3872:	4c 89 e0             	mov    rax,r12
  8a3875:	48 63 d3             	movsxd rdx,ebx
  8a3878:	eb 00                	jmp    8a387a <_ZN12KGlobalValueD1Ev@@Base+0x386>
  8a387a:	89 d3                	mov    ebx,edx
  8a387c:	49 89 c4             	mov    r12,rax
  8a387f:	48 8d 45 cf          	lea    rax,[rbp-0x31]
  8a3883:	48 89 c7             	mov    rdi,rax
  8a3886:	e8 4d 8a ba ff       	call   44c2d8 <_ZNSaIcED1Ev@plt>
  8a388b:	4c 89 e0             	mov    rax,r12
  8a388e:	48 63 d3             	movsxd rdx,ebx
  8a3891:	48 89 c7             	mov    rdi,rax
  8a3894:	e8 8f 7f ba ff       	call   44b828 <_Unwind_Resume@plt>
  8a3899:	48 8d 45 cf          	lea    rax,[rbp-0x31]
  8a389d:	48 89 c7             	mov    rdi,rax
  8a38a0:	e8 33 8a ba ff       	call   44c2d8 <_ZNSaIcED1Ev@plt>
  8a38a5:	84 db                	test   bl,bl
  8a38a7:	0f 84 ac 00 00 00    	je     8a3959 <_ZN12KGlobalValueD1Ev@@Base+0x465>
  8a38ad:	48 8d 45 df          	lea    rax,[rbp-0x21]
  8a38b1:	48 89 c7             	mov    rdi,rax
  8a38b4:	e8 af 85 ba ff       	call   44be68 <_ZNSaIcEC1Ev@plt>
  8a38b9:	48 8d 55 df          	lea    rdx,[rbp-0x21]
  8a38bd:	48 8b 4d e0          	mov    rcx,QWORD PTR [rbp-0x20]
  8a38c1:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  8a38c5:	48 89 ce             	mov    rsi,rcx
  8a38c8:	48 89 c7             	mov    rdi,rax
  8a38cb:	e8 f8 88 ba ff       	call   44c1c8 <_ZNSsC1EPKcRKSaIcE@plt>
  8a38d0:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  8a38d4:	48 89 c6             	mov    rsi,rax
  8a38d7:	48 8b 05 8a 7f 5e 01 	mov    rax,QWORD PTR [rip+0x15e7f8a]        # 1e8b868 <Lua_mapFuncLib@@Base-0xfee678>
  8a38de:	48 89 c7             	mov    rdi,rax
  8a38e1:	e8 f4 60 00 00       	call   8a99da <_ZN12KGlobalValueD1Ev@@Base+0x64e6>
  8a38e6:	48 8b 00             	mov    rax,QWORD PTR [rax]
  8a38e9:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  8a38ed:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  8a38f1:	48 89 c7             	mov    rdi,rax
  8a38f4:	e8 af 88 ba ff       	call   44c1a8 <_ZNSsD1Ev@plt>
  8a38f9:	eb 38                	jmp    8a3933 <_ZN12KGlobalValueD1Ev@@Base+0x43f>
  8a38fb:	89 d3                	mov    ebx,edx
  8a38fd:	49 89 c4             	mov    r12,rax
  8a3900:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  8a3904:	48 89 c7             	mov    rdi,rax
  8a3907:	e8 9c 88 ba ff       	call   44c1a8 <_ZNSsD1Ev@plt>
  8a390c:	4c 89 e0             	mov    rax,r12
  8a390f:	48 63 d3             	movsxd rdx,ebx
  8a3912:	eb 00                	jmp    8a3914 <_ZN12KGlobalValueD1Ev@@Base+0x420>
  8a3914:	89 d3                	mov    ebx,edx
  8a3916:	49 89 c4             	mov    r12,rax
  8a3919:	48 8d 45 df          	lea    rax,[rbp-0x21]
  8a391d:	48 89 c7             	mov    rdi,rax
  8a3920:	e8 b3 89 ba ff       	call   44c2d8 <_ZNSaIcED1Ev@plt>
  8a3925:	4c 89 e0             	mov    rax,r12
  8a3928:	48 63 d3             	movsxd rdx,ebx
  8a392b:	48 89 c7             	mov    rdi,rax
  8a392e:	e8 f5 7e ba ff       	call   44b828 <_Unwind_Resume@plt>
  8a3933:	48 8d 45 df          	lea    rax,[rbp-0x21]
  8a3937:	48 89 c7             	mov    rdi,rax
  8a393a:	e8 99 89 ba ff       	call   44c2d8 <_ZNSaIcED1Ev@plt>
  8a393f:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  8a3944:	74 13                	je     8a3959 <_ZN12KGlobalValueD1Ev@@Base+0x465>
  8a3946:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  8a394a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  8a394e:	48 89 d6             	mov    rsi,rdx
  8a3951:	48 89 c7             	mov    rdi,rax
  8a3954:	e8 f5 5e 00 00       	call   8a984e <_ZN12KGlobalValueD1Ev@@Base+0x635a>
  8a3959:	b8 00 00 00 00       	mov    eax,0x0
  8a395e:	48 83 c4 60          	add    rsp,0x60
  8a3962:	5b                   	pop    rbx
  8a3963:	41 5c                	pop    r12
  8a3965:	c9                   	leave
  8a3966:	c3                   	ret
