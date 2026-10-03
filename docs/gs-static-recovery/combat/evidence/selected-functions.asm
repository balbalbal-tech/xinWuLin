
# ARCHIVE ENTRY: evidence/function-4b9eee.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000004b9eee <.data+0xb9eee>:
  4b9eee:	push   rbp
  4b9eef:	mov    rbp,rsp
  4b9ef2:	mov    QWORD PTR [rbp-0x8],rdi
  4b9ef6:	mov    rax,QWORD PTR [rbp-0x8]
  4b9efa:	mov    eax,DWORD PTR [rax+0x138]
  4b9f00:	and    eax,0x200
  4b9f05:	leave
  4b9f06:	ret
  4b9f07:	nop


# ARCHIVE ENTRY: evidence/function-4d483a.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000004d483a <.data+0xd483a>:
  4d483a:	push   rbp
  4d483b:	mov    rbp,rsp
  4d483e:	mov    QWORD PTR [rbp-0x8],rdi
  4d4842:	mov    DWORD PTR [rbp-0xc],esi
  4d4845:	mov    edx,DWORD PTR [rbp-0xc]
  4d4848:	mov    rax,QWORD PTR [rbp-0x8]
  4d484c:	movsxd rdx,edx
  4d484f:	mov    eax,DWORD PTR [rax+rdx*4]
  4d4852:	leave
  4d4853:	ret


# ARCHIVE ENTRY: evidence/function-4d4a00.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000004d4a00 <.data+0xd4a00>:
  4d4a00:	push   rbp
  4d4a01:	mov    rbp,rsp
  4d4a04:	sub    rsp,0x10
  4d4a08:	mov    DWORD PTR [rbp-0x4],edi
  4d4a0b:	mov    edi,0x64
  4d4a10:	call   0xf628c6
  4d4a15:	cmp    eax,DWORD PTR [rbp-0x4]
  4d4a18:	setl   al
  4d4a1b:	movzx  eax,al
  4d4a1e:	leave
  4d4a1f:	ret


# ARCHIVE ENTRY: evidence/function-5b4484.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000005b4484 <.data+0x1b4484>:
  5b4484:	push   rbp
  5b4485:	mov    rbp,rsp
  5b4488:	push   rbx
  5b4489:	sub    rsp,0xd8
  5b4490:	mov    QWORD PTR [rbp-0xa8],rdi
  5b4497:	mov    DWORD PTR [rbp-0xac],esi
  5b449d:	mov    DWORD PTR [rbp-0xb0],edx
  5b44a3:	mov    DWORD PTR [rbp-0xb4],ecx
  5b44a9:	mov    DWORD PTR [rbp-0xb8],r8d
  5b44b0:	mov    DWORD PTR [rbp-0xbc],r9d
  5b44b7:	mov    eax,DWORD PTR [rbp+0x10]
  5b44ba:	mov    BYTE PTR [rbp-0xc0],al
  5b44c0:	mov    rax,QWORD PTR [rbp-0xa8]
  5b44c7:	mov    eax,DWORD PTR [rax+0x15c]
  5b44cd:	cmp    eax,0xb
  5b44d0:	jne    0x5b44dc
  5b44d2:	mov    eax,0x0
  5b44d7:	jmp    0x5b55ac
  5b44dc:	mov    edx,DWORD PTR [rbp-0xb4]
  5b44e2:	mov    eax,DWORD PTR [rbp-0xb0]
  5b44e8:	mov    r8d,0xffffffff
  5b44ee:	mov    ecx,0x0
  5b44f3:	mov    esi,eax
  5b44f5:	mov    rax,QWORD PTR [rip+0x18d9424]        # 0x1e8d920
  5b44fc:	mov    rdi,rax
  5b44ff:	call   0x6c0140
  5b4504:	mov    QWORD PTR [rbp-0x98],rax
  5b450b:	cmp    QWORD PTR [rbp-0x98],0x0
  5b4513:	jne    0x5b451f
  5b4515:	mov    eax,0x0
  5b451a:	jmp    0x5b55ac
  5b451f:	mov    rax,QWORD PTR [rbp-0x98]
  5b4526:	mov    rax,QWORD PTR [rax]
  5b4529:	add    rax,0x10
  5b452d:	mov    rax,QWORD PTR [rax]
  5b4530:	mov    rdx,QWORD PTR [rbp-0x98]
  5b4537:	mov    esi,0x4
  5b453c:	mov    rdi,rdx
  5b453f:	call   rax
  5b4541:	mov    DWORD PTR [rbp-0x8c],eax
  5b4547:	mov    rax,QWORD PTR [rbp-0xa8]
  5b454e:	mov    eax,DWORD PTR [rax+0x140]
  5b4554:	cmp    eax,0x5
  5b4557:	je     0x5b456b
  5b4559:	mov    rax,QWORD PTR [rbp-0xa8]
  5b4560:	mov    eax,DWORD PTR [rax+0x140]
  5b4566:	cmp    eax,0x6
  5b4569:	jne    0x5b45b4
  5b456b:	mov    rax,QWORD PTR [rbp-0x98]
  5b4572:	mov    rax,QWORD PTR [rax]
  5b4575:	add    rax,0x18
  5b4579:	mov    rax,QWORD PTR [rax]
  5b457c:	mov    edx,DWORD PTR [rbp-0xb4]
  5b4582:	mov    rcx,QWORD PTR [rbp-0x98]
  5b4589:	mov    esi,0x1
  5b458e:	mov    rdi,rcx
  5b4591:	call   rax
  5b4593:	mov    DWORD PTR [rbp-0x74],eax
  5b4596:	mov    eax,DWORD PTR [rbp-0x74]
  5b4599:	and    eax,0x20
  5b459c:	test   eax,eax
  5b459e:	jne    0x5b45b4
  5b45a0:	mov    eax,DWORD PTR [rbp-0x74]
  5b45a3:	and    eax,0x10
  5b45a6:	test   eax,eax
  5b45a8:	jne    0x5b45b4
  5b45aa:	mov    eax,0x0
  5b45af:	jmp    0x5b55ac
  5b45b4:	mov    rax,QWORD PTR [rbp-0xa8]
  5b45bb:	mov    eax,DWORD PTR [rax+0x1448]
  5b45c1:	and    eax,0x200
  5b45c6:	test   eax,eax
  5b45c8:	je     0x5b45d4
  5b45ca:	mov    eax,0x0
  5b45cf:	jmp    0x5b55ac
  5b45d4:	cmp    DWORD PTR [rbp-0x8c],0x3
  5b45db:	je     0x5b4624
  5b45dd:	cmp    DWORD PTR [rbp-0x8c],0x19
  5b45e4:	je     0x5b4624
  5b45e6:	mov    rax,QWORD PTR [rbp-0xa8]
  5b45ed:	mov    eax,DWORD PTR [rax+0x1448]
  5b45f3:	and    eax,0x80000
  5b45f8:	test   eax,eax
  5b45fa:	jne    0x5b461d
  5b45fc:	mov    rax,QWORD PTR [rbp-0xa8]
  5b4603:	add    rax,0x1c0
  5b4609:	mov    esi,0xc1
  5b460e:	mov    rdi,rax
  5b4611:	call   0x4d483a
  5b4616:	and    eax,0x4
  5b4619:	test   eax,eax
  5b461b:	je     0x5b4624
  5b461d:	mov    eax,0x1
  5b4622:	jmp    0x5b4629
  5b4624:	mov    eax,0x0
  5b4629:	test   al,al
  5b462b:	je     0x5b4637
  5b462d:	mov    eax,0x0
  5b4632:	jmp    0x5b55ac
  5b4637:	call   0x4bb04d
  5b463c:	mov    rdx,QWORD PTR [rbp-0xa8]
  5b4643:	mov    rcx,QWORD PTR [rbp-0x98]
  5b464a:	mov    rsi,rcx
  5b464d:	mov    rdi,rax
  5b4650:	call   0xcd336a
  5b4655:	xor    eax,0x1
  5b4658:	test   al,al
  5b465a:	je     0x5b4666
  5b465c:	mov    eax,0x0
  5b4661:	jmp    0x5b55ac
  5b4666:	mov    rax,QWORD PTR [rbp-0xa8]
  5b466d:	add    rax,0x1c0
  5b4673:	mov    esi,0x11d
  5b4678:	mov    rdi,rax
  5b467b:	call   0x4d483a
  5b4680:	mov    edi,eax
  5b4682:	call   0x4d4a00
  5b4687:	test   eax,eax
  5b4689:	je     0x5b46d8
  5b468b:	mov    rax,QWORD PTR [rbp-0x98]
  5b4692:	mov    rax,QWORD PTR [rax]
  5b4695:	add    rax,0x10
  5b4699:	mov    rax,QWORD PTR [rax]
  5b469c:	mov    rdx,QWORD PTR [rbp-0x98]
  5b46a3:	mov    esi,0xb
  5b46a8:	mov    rdi,rdx
  5b46ab:	call   rax
  5b46ad:	and    eax,0x400
  5b46b2:	test   eax,eax
  5b46b4:	je     0x5b46d8
  5b46b6:	cmp    DWORD PTR [rbp-0x8c],0x3
  5b46bd:	je     0x5b46d8
  5b46bf:	cmp    DWORD PTR [rbp-0x8c],0x19
  5b46c6:	je     0x5b46d8
  5b46c8:	cmp    DWORD PTR [rbp-0x8c],0x0
  5b46cf:	je     0x5b46d8
  5b46d1:	mov    eax,0x1
  5b46d6:	jmp    0x5b46dd
  5b46d8:	mov    eax,0x0
  5b46dd:	test   al,al
  5b46df:	je     0x5b46eb
  5b46e1:	mov    eax,0x0
  5b46e6:	jmp    0x5b55ac
  5b46eb:	mov    rax,QWORD PTR [rip+0x18d9dd6]        # 0x1e8e4c8
  5b46f2:	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b46f9:	mov    edx,DWORD PTR [rbp-0xac]
  5b46ff:	mov    esi,edx
  5b4701:	mov    rdi,rax
  5b4704:	call   0x4bb42e
  5b4709:	mov    QWORD PTR [rbp-0x88],rax
  5b4710:	cmp    QWORD PTR [rbp-0x88],0x0
  5b4718:	je     0x5b472d
  5b471a:	mov    rax,QWORD PTR [rbp-0x88]
  5b4721:	mov    rdi,rax
  5b4724:	call   0x4d48bc
  5b4729:	test   eax,eax
  5b472b:	jne    0x5b4734
  5b472d:	mov    eax,0x1
  5b4732:	jmp    0x5b4739
  5b4734:	mov    eax,0x0
  5b4739:	test   al,al
  5b473b:	je     0x5b4747
  5b473d:	mov    eax,0x0
  5b4742:	jmp    0x5b55ac
  5b4747:	mov    rax,QWORD PTR [rbp-0x88]
  5b474e:	mov    eax,DWORD PTR [rax+0x15c]
  5b4754:	cmp    eax,0x4
  5b4757:	je     0x5b476b
  5b4759:	mov    rax,QWORD PTR [rbp-0x88]
  5b4760:	mov    eax,DWORD PTR [rax+0x15c]
  5b4766:	cmp    eax,0xe
  5b4769:	jne    0x5b47c2
  5b476b:	mov    rax,QWORD PTR [rbp-0x88]
  5b4772:	mov    edx,DWORD PTR [rax+0x1348]
  5b4778:	mov    rax,QWORD PTR [rip+0x18d9d49]        # 0x1e8e4c8
  5b477f:	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b4786:	mov    esi,edx
  5b4788:	mov    rdi,rax
  5b478b:	call   0x4bb42e
  5b4790:	mov    QWORD PTR [rbp-0x88],rax
  5b4797:	cmp    QWORD PTR [rbp-0x88],0x0
  5b479f:	jne    0x5b47ab
  5b47a1:	mov    eax,0x0
  5b47a6:	jmp    0x5b55ac
  5b47ab:	mov    rax,QWORD PTR [rbp-0x88]
  5b47b2:	mov    rdi,rax
  5b47b5:	call   0x4d48bc
  5b47ba:	mov    DWORD PTR [rbp-0xac],eax
  5b47c0:	jmp    0x5b4829
  5b47c2:	mov    rax,QWORD PTR [rbp-0x88]
  5b47c9:	mov    eax,DWORD PTR [rax+0x15c]
  5b47cf:	cmp    eax,0x7
  5b47d2:	jne    0x5b4829
  5b47d4:	mov    rax,QWORD PTR [rbp-0x88]
  5b47db:	mov    edx,DWORD PTR [rax+0xe8]
  5b47e1:	mov    rax,QWORD PTR [rip+0x18d9ce0]        # 0x1e8e4c8
  5b47e8:	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b47ef:	mov    esi,edx
  5b47f1:	mov    rdi,rax
  5b47f4:	call   0x4bb42e
  5b47f9:	mov    QWORD PTR [rbp-0x88],rax
  5b4800:	cmp    QWORD PTR [rbp-0x88],0x0
  5b4808:	jne    0x5b4814
  5b480a:	mov    eax,0x0
  5b480f:	jmp    0x5b55ac
  5b4814:	mov    rax,QWORD PTR [rbp-0x88]
  5b481b:	mov    rdi,rax
  5b481e:	call   0x4d48bc
  5b4823:	mov    DWORD PTR [rbp-0xac],eax
  5b4829:	mov    rax,QWORD PTR [rbp-0xa8]
  5b4830:	mov    eax,DWORD PTR [rax+0x15c]
  5b4836:	cmp    eax,0x6
  5b4839:	je     0x5b484d
  5b483b:	mov    rax,QWORD PTR [rbp-0xa8]
  5b4842:	mov    eax,DWORD PTR [rax+0x15c]
  5b4848:	cmp    eax,0x8
  5b484b:	jne    0x5b4857
  5b484d:	mov    eax,0x0
  5b4852:	jmp    0x5b55ac
  5b4857:	mov    rax,QWORD PTR [rbp-0xa8]
  5b485e:	mov    eax,DWORD PTR [rax+0x15c]
  5b4864:	cmp    eax,0x7
  5b4867:	jne    0x5b48a8
  5b4869:	mov    rax,QWORD PTR [rbp-0xa8]
  5b4870:	mov    rdi,rax
  5b4873:	call   0x5ce6fc
  5b4878:	mov    QWORD PTR [rbp-0x70],rax
  5b487c:	mov    rax,QWORD PTR [rbp-0x70]
  5b4880:	mov    ebx,DWORD PTR [rax+0x178]
  5b4886:	mov    rax,QWORD PTR [rbp-0x88]
  5b488d:	mov    rdi,rax
  5b4890:	call   0x4d48bc
  5b4895:	cmp    ebx,eax
  5b4897:	setne  al
  5b489a:	test   al,al
  5b489c:	je     0x5b48a8
  5b489e:	mov    eax,0x0
  5b48a3:	jmp    0x5b55ac
  5b48a8:	cmp    DWORD PTR [rbp-0x8c],0x3
  5b48af:	je     0x5b52a9
  5b48b5:	cmp    DWORD PTR [rbp-0x8c],0x19
  5b48bc:	je     0x5b52a9
  5b48c2:	mov    rax,QWORD PTR [rbp-0xa8]
  5b48c9:	mov    eax,DWORD PTR [rax+0x15c]
  5b48cf:	cmp    eax,0x5
  5b48d2:	je     0x5b490e
  5b48d4:	mov    rax,QWORD PTR [rbp-0xa8]
  5b48db:	mov    eax,DWORD PTR [rax+0x15c]
  5b48e1:	cmp    eax,0xd
  5b48e4:	je     0x5b490e
  5b48e6:	mov    rax,QWORD PTR [rbp-0xa8]
  5b48ed:	mov    eax,DWORD PTR [rax+0x15c]
  5b48f3:	cmp    eax,0xe
  5b48f6:	je     0x5b490e
  5b48f8:	mov    rax,QWORD PTR [rbp-0xa8]
  5b48ff:	mov    eax,DWORD PTR [rax+0x15c]
  5b4905:	cmp    eax,0x7
  5b4908:	jne    0x5b4b8a
  5b490e:	mov    rax,QWORD PTR [rbp-0x88]
  5b4915:	mov    eax,DWORD PTR [rax+0x15c]
  5b491b:	cmp    eax,0x5
  5b491e:	je     0x5b495a
  5b4920:	mov    rax,QWORD PTR [rbp-0x88]
  5b4927:	mov    eax,DWORD PTR [rax+0x15c]
  5b492d:	cmp    eax,0xd
  5b4930:	je     0x5b495a
  5b4932:	mov    rax,QWORD PTR [rbp-0x88]
  5b4939:	mov    eax,DWORD PTR [rax+0x15c]
  5b493f:	cmp    eax,0xe
  5b4942:	je     0x5b495a
  5b4944:	mov    rax,QWORD PTR [rbp-0x88]
  5b494b:	mov    eax,DWORD PTR [rax+0x15c]
  5b4951:	cmp    eax,0x7
  5b4954:	jne    0x5b4b8a
  5b495a:	mov    rax,QWORD PTR [rbp-0x88]
  5b4961:	mov    QWORD PTR [rbp-0x68],rax
  5b4965:	mov    rax,QWORD PTR [rbp-0x68]
  5b4969:	mov    eax,DWORD PTR [rax+0x15c]
  5b496f:	cmp    eax,0x5
  5b4972:	je     0x5b4a07
  5b4978:	mov    rax,QWORD PTR [rbp-0x68]
  5b497c:	mov    eax,DWORD PTR [rax+0xe8]
  5b4982:	test   eax,eax
  5b4984:	jle    0x5b49ff
  5b4986:	mov    rax,QWORD PTR [rbp-0x68]
  5b498a:	mov    eax,DWORD PTR [rax+0xec]
  5b4990:	test   eax,eax
  5b4992:	je     0x5b49ff
  5b4994:	mov    rax,QWORD PTR [rbp-0x68]
  5b4998:	mov    edx,DWORD PTR [rax+0xe8]
  5b499e:	mov    rax,QWORD PTR [rip+0x18d9b23]        # 0x1e8e4c8
  5b49a5:	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b49ac:	mov    esi,edx
  5b49ae:	mov    rdi,rax
  5b49b1:	call   0x4bb42e
  5b49b6:	mov    QWORD PTR [rbp-0x58],rax
  5b49ba:	cmp    QWORD PTR [rbp-0x58],0x0
  5b49bf:	je     0x5b49e2
  5b49c1:	mov    rax,QWORD PTR [rbp-0x58]
  5b49c5:	mov    rdi,rax
  5b49c8:	call   0x4b9eca
  5b49cd:	mov    rdx,QWORD PTR [rbp-0x68]
  5b49d1:	mov    edx,DWORD PTR [rdx+0xec]
  5b49d7:	cmp    eax,edx
  5b49d9:	jne    0x5b49e2
  5b49db:	mov    eax,0x1
  5b49e0:	jmp    0x5b49e7
  5b49e2:	mov    eax,0x0
  5b49e7:	test   al,al
  5b49e9:	je     0x5b49f5
  5b49eb:	mov    rax,QWORD PTR [rbp-0x58]
  5b49ef:	mov    QWORD PTR [rbp-0x68],rax
  5b49f3:	jmp    0x5b4a07
  5b49f5:	mov    QWORD PTR [rbp-0x68],0x0
  5b49fd:	jmp    0x5b4a07
  5b49ff:	mov    QWORD PTR [rbp-0x68],0x0
  5b4a07:	mov    rax,QWORD PTR [rbp-0xa8]
  5b4a0e:	mov    QWORD PTR [rbp-0x60],rax
  5b4a12:	mov    rax,QWORD PTR [rbp-0x60]
  5b4a16:	mov    eax,DWORD PTR [rax+0x15c]
  5b4a1c:	cmp    eax,0x5
  5b4a1f:	je     0x5b4ab4
  5b4a25:	mov    rax,QWORD PTR [rbp-0x60]
  5b4a29:	mov    eax,DWORD PTR [rax+0xe8]
  5b4a2f:	test   eax,eax
  5b4a31:	jle    0x5b4aac
  5b4a33:	mov    rax,QWORD PTR [rbp-0x60]
  5b4a37:	mov    eax,DWORD PTR [rax+0xec]
  5b4a3d:	test   eax,eax
  5b4a3f:	je     0x5b4aac
  5b4a41:	mov    rax,QWORD PTR [rbp-0x60]
  5b4a45:	mov    edx,DWORD PTR [rax+0xe8]
  5b4a4b:	mov    rax,QWORD PTR [rip+0x18d9a76]        # 0x1e8e4c8
  5b4a52:	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b4a59:	mov    esi,edx
  5b4a5b:	mov    rdi,rax
  5b4a5e:	call   0x4bb42e
  5b4a63:	mov    QWORD PTR [rbp-0x50],rax
  5b4a67:	cmp    QWORD PTR [rbp-0x50],0x0
  5b4a6c:	je     0x5b4a8f
  5b4a6e:	mov    rax,QWORD PTR [rbp-0x50]
  5b4a72:	mov    rdi,rax
  5b4a75:	call   0x4b9eca
  5b4a7a:	mov    rdx,QWORD PTR [rbp-0x60]
  5b4a7e:	mov    edx,DWORD PTR [rdx+0xec]
  5b4a84:	cmp    eax,edx
  5b4a86:	jne    0x5b4a8f
  5b4a88:	mov    eax,0x1
  5b4a8d:	jmp    0x5b4a94
  5b4a8f:	mov    eax,0x0
  5b4a94:	test   al,al
  5b4a96:	je     0x5b4aa2
  5b4a98:	mov    rax,QWORD PTR [rbp-0x50]
  5b4a9c:	mov    QWORD PTR [rbp-0x60],rax
  5b4aa0:	jmp    0x5b4ab4
  5b4aa2:	mov    QWORD PTR [rbp-0x60],0x0
  5b4aaa:	jmp    0x5b4ab4
  5b4aac:	mov    QWORD PTR [rbp-0x60],0x0
  5b4ab4:	cmp    QWORD PTR [rbp-0x68],0x0
  5b4ab9:	je     0x5b4ae9
  5b4abb:	cmp    QWORD PTR [rbp-0x60],0x0
  5b4ac0:	je     0x5b4ae9
  5b4ac2:	mov    rax,QWORD PTR [rbp-0x68]
  5b4ac6:	mov    edx,DWORD PTR [rax+0x1448]
  5b4acc:	mov    rax,QWORD PTR [rbp-0x60]
  5b4ad0:	mov    eax,DWORD PTR [rax+0x1448]
  5b4ad6:	xor    eax,edx
  5b4ad8:	and    eax,0x8
  5b4adb:	test   eax,eax
  5b4add:	je     0x5b4ae9
  5b4adf:	mov    eax,0x0
  5b4ae4:	jmp    0x5b55ac
  5b4ae9:	cmp    QWORD PTR [rbp-0x60],0x0
  5b4aee:	je     0x5b4b34
  5b4af0:	mov    rax,QWORD PTR [rbp-0x60]
  5b4af4:	mov    eax,DWORD PTR [rax+0x1448]
  5b4afa:	and    eax,0x8
  5b4afd:	test   eax,eax
  5b4aff:	je     0x5b4b34
  5b4b01:	mov    rax,QWORD PTR [rbp-0x98]
  5b4b08:	mov    rax,QWORD PTR [rax]
  5b4b0b:	add    rax,0x18
  5b4b0f:	mov    rax,QWORD PTR [rax]
  5b4b12:	mov    edx,DWORD PTR [rbp-0xb4]
  5b4b18:	mov    rcx,QWORD PTR [rbp-0x98]
  5b4b1f:	mov    esi,0x8
  5b4b24:	mov    rdi,rcx
  5b4b27:	call   rax
  5b4b29:	test   eax,eax
  5b4b2b:	jne    0x5b4b34
  5b4b2d:	mov    eax,0x1
  5b4b32:	jmp    0x5b4b39
  5b4b34:	mov    eax,0x0
  5b4b39:	test   al,al
  5b4b3b:	je     0x5b4b47
  5b4b3d:	mov    eax,0x0
  5b4b42:	jmp    0x5b55ac
  5b4b47:	cmp    DWORD PTR [rbp-0x8c],0x1a
  5b4b4e:	jne    0x5b4b8a
  5b4b50:	cmp    QWORD PTR [rbp-0x68],0x0
  5b4b55:	je     0x5b4b68
  5b4b57:	mov    rax,QWORD PTR [rbp-0x68]
  5b4b5b:	mov    eax,DWORD PTR [rax+0x1448]
  5b4b61:	and    eax,0x8
  5b4b64:	test   eax,eax
  5b4b66:	jne    0x5b4b80
  5b4b68:	cmp    QWORD PTR [rbp-0x60],0x0
  5b4b6d:	je     0x5b4b8a
  5b4b6f:	mov    rax,QWORD PTR [rbp-0x60]
  5b4b73:	mov    eax,DWORD PTR [rax+0x1448]
  5b4b79:	and    eax,0x8
  5b4b7c:	test   eax,eax
  5b4b7e:	je     0x5b4b8a
  5b4b80:	mov    eax,0x0
  5b4b85:	jmp    0x5b55ac
  5b4b8a:	mov    rax,QWORD PTR [rbp-0xa8]
  5b4b91:	add    rax,0x1c0
  5b4b97:	mov    esi,0xc2
  5b4b9c:	mov    rdi,rax
  5b4b9f:	call   0x4d483a
  5b4ba4:	and    eax,0x1
  5b4ba7:	test   al,al
  5b4ba9:	je     0x5b4c4c
  5b4baf:	mov    rax,QWORD PTR [rbp-0xa8]
  5b4bb6:	mov    rdi,rax
  5b4bb9:	call   0x5d74f8
  5b4bbe:	mov    QWORD PTR [rbp-0x48],rax
  5b4bc2:	cmp    QWORD PTR [rbp-0x48],0x0
  5b4bc7:	je     0x5b4bf1
  5b4bc9:	mov    rax,QWORD PTR [rbp-0x48]
  5b4bcd:	mov    rax,QWORD PTR [rax]
  5b4bd0:	add    rax,0x10
  5b4bd4:	mov    rax,QWORD PTR [rax]
  5b4bd7:	mov    rdx,QWORD PTR [rbp-0x48]
  5b4bdb:	mov    esi,0x4
  5b4be0:	mov    rdi,rdx
  5b4be3:	call   rax
  5b4be5:	cmp    eax,0xd
  5b4be8:	jne    0x5b4bf1
  5b4bea:	mov    eax,0x1
  5b4bef:	jmp    0x5b4bf6
  5b4bf1:	mov    eax,0x0
  5b4bf6:	test   al,al
  5b4bf8:	je     0x5b4c4c
  5b4bfa:	mov    rax,QWORD PTR [rbp-0x48]
  5b4bfe:	mov    rax,QWORD PTR [rax]
  5b4c01:	add    rax,0x18
  5b4c05:	mov    rax,QWORD PTR [rax]
  5b4c08:	mov    rdx,QWORD PTR [rbp-0xa8]
  5b4c0f:	movzx  edx,BYTE PTR [rdx+0x138a]
  5b4c16:	movsx  edx,dl
  5b4c19:	mov    rcx,QWORD PTR [rbp-0x48]
  5b4c1d:	mov    esi,0x42
  5b4c22:	mov    rdi,rcx
  5b4c25:	call   rax
  5b4c27:	mov    DWORD PTR [rbp-0x40],eax
  5b4c2a:	cmp    DWORD PTR [rbp-0x40],0x0
  5b4c2e:	jle    0x5b4c42
  5b4c30:	mov    rax,QWORD PTR [rbp-0xa8]
  5b4c37:	mov    eax,DWORD PTR [rax+0x18b0]
  5b4c3d:	cmp    eax,DWORD PTR [rbp-0x40]
  5b4c40:	jge    0x5b4c4c
  5b4c42:	mov    eax,0x0
  5b4c47:	jmp    0x5b55ac
  5b4c4c:	mov    rax,QWORD PTR [rbp-0xa8]
  5b4c53:	mov    eax,DWORD PTR [rax+0x140]
  5b4c59:	cmp    eax,0xa
  5b4c5c:	jne    0x5b4c98
  5b4c5e:	mov    rax,QWORD PTR [rbp-0xa8]
  5b4c65:	mov    edx,DWORD PTR [rax+0xc]
  5b4c68:	mov    eax,DWORD PTR [rbp-0xac]
  5b4c6e:	mov    ecx,0x0
  5b4c73:	mov    esi,eax
  5b4c75:	mov    rax,QWORD PTR [rip+0x18d984c]        # 0x1e8e4c8
  5b4c7c:	lea    rdi,[rax+0x28]
  5b4c80:	call   0x4c8f0a
  5b4c85:	mov    DWORD PTR [rbp-0x3c],eax
  5b4c88:	cmp    DWORD PTR [rbp-0x3c],0x8
  5b4c8c:	jne    0x5b4c98
  5b4c8e:	mov    eax,0x0
  5b4c93:	jmp    0x5b55ac
  5b4c98:	mov    rax,QWORD PTR [rbp-0xa8]
  5b4c9f:	mov    eax,DWORD PTR [rax+0x18d0]
  5b4ca5:	test   eax,eax
  5b4ca7:	jle    0x5b4cce
  5b4ca9:	mov    rax,QWORD PTR [rip+0x18d9818]        # 0x1e8e4c8
  5b4cb0:	mov    edx,DWORD PTR [rax+0x1c]
  5b4cb3:	mov    rax,QWORD PTR [rbp-0xa8]
  5b4cba:	mov    eax,DWORD PTR [rax+0x18d0]
  5b4cc0:	cmp    edx,eax
  5b4cc2:	jge    0x5b4cce
  5b4cc4:	mov    eax,0x0
  5b4cc9:	jmp    0x5b55ac
  5b4cce:	mov    rax,QWORD PTR [rbp-0xa8]
  5b4cd5:	add    rax,0x1c0
  5b4cdb:	mov    esi,0xbb
  5b4ce0:	mov    rdi,rax
  5b4ce3:	call   0x4d483a
  5b4ce8:	test   eax,eax
  5b4cea:	je     0x5b4d06
  5b4cec:	mov    rax,QWORD PTR [rbp-0xa8]
  5b4cf3:	mov    rdi,rax
  5b4cf6:	call   0x4b9eee
  5b4cfb:	test   eax,eax
  5b4cfd:	je     0x5b4d06
  5b4cff:	mov    eax,0x1
  5b4d04:	jmp    0x5b4d0b
  5b4d06:	mov    eax,0x0
  5b4d0b:	test   al,al
  5b4d0d:	je     0x5b4fd6
  5b4d13:	mov    rax,QWORD PTR [rbp-0x88]
  5b4d1a:	mov    rdi,rax
  5b4d1d:	call   0x4b9eee
  5b4d22:	test   eax,eax
  5b4d24:	je     0x5b4d59
  5b4d26:	mov    rax,QWORD PTR [rbp-0xa8]
  5b4d2d:	mov    edx,DWORD PTR [rax+0xc]
  5b4d30:	mov    eax,DWORD PTR [rbp-0xac]
  5b4d36:	mov    ecx,0x0
  5b4d3b:	mov    esi,eax
  5b4d3d:	mov    rax,QWORD PTR [rip+0x18d9784]        # 0x1e8e4c8
  5b4d44:	lea    rdi,[rax+0x28]
  5b4d48:	call   0x4c8f0a
  5b4d4d:	cmp    eax,0x8
  5b4d50:	jne    0x5b4d59
  5b4d52:	mov    eax,0x1
  5b4d57:	jmp    0x5b4d5e
  5b4d59:	mov    eax,0x0
  5b4d5e:	test   al,al
  5b4d60:	je     0x5b4fd6
  5b4d66:	mov    rax,QWORD PTR [rbp-0x98]
  5b4d6d:	mov    rax,QWORD PTR [rax]
  5b4d70:	add    rax,0x10
  5b4d74:	mov    rax,QWORD PTR [rax]
  5b4d77:	mov    rdx,QWORD PTR [rbp-0x98]
  5b4d7e:	mov    esi,0x4
  5b4d83:	mov    rdi,rdx
  5b4d86:	call   rax
  5b4d88:	test   eax,eax
  5b4d8a:	je     0x5b4e5b
  5b4d90:	mov    rax,QWORD PTR [rbp-0x98]
  5b4d97:	mov    rax,QWORD PTR [rax]
  5b4d9a:	add    rax,0x10
  5b4d9e:	mov    rax,QWORD PTR [rax]
  5b4da1:	mov    rdx,QWORD PTR [rbp-0x98]
  5b4da8:	mov    esi,0x6
  5b4dad:	mov    rdi,rdx
  5b4db0:	call   rax
  5b4db2:	cmp    eax,0x6
  5b4db5:	jg     0x5b4e5b
  5b4dbb:	mov    rax,QWORD PTR [rbp-0x98]
  5b4dc2:	mov    rax,QWORD PTR [rax]
  5b4dc5:	add    rax,0x10
  5b4dc9:	mov    rax,QWORD PTR [rax]
  5b4dcc:	mov    rdx,QWORD PTR [rbp-0x98]
  5b4dd3:	mov    esi,0x6
  5b4dd8:	mov    rdi,rdx
  5b4ddb:	call   rax
  5b4ddd:	cmp    eax,0x3
  5b4de0:	je     0x5b4e5b
  5b4de2:	mov    rax,QWORD PTR [rbp-0x98]
  5b4de9:	mov    rax,QWORD PTR [rax]
  5b4dec:	add    rax,0x10
  5b4df0:	mov    rax,QWORD PTR [rax]
  5b4df3:	mov    rdx,QWORD PTR [rbp-0x98]
  5b4dfa:	mov    esi,0x6
  5b4dff:	mov    rdi,rdx
  5b4e02:	call   rax
  5b4e04:	cmp    eax,0x7
  5b4e07:	je     0x5b4e5b
  5b4e09:	mov    rax,QWORD PTR [rbp-0x98]
  5b4e10:	mov    rax,QWORD PTR [rax]
  5b4e13:	add    rax,0x10
  5b4e17:	mov    rax,QWORD PTR [rax]
  5b4e1a:	mov    rdx,QWORD PTR [rbp-0x98]
  5b4e21:	mov    esi,0x4
  5b4e26:	mov    rdi,rdx
  5b4e29:	call   rax
  5b4e2b:	cmp    eax,0xd
  5b4e2e:	je     0x5b4e5b
  5b4e30:	cmp    DWORD PTR [rbp-0xb0],0x14a
  5b4e3a:	je     0x5b4e5b
  5b4e3c:	cmp    DWORD PTR [rbp-0xb0],0x14b
  5b4e46:	je     0x5b4e5b
  5b4e48:	cmp    DWORD PTR [rbp-0xb0],0x14c
  5b4e52:	je     0x5b4e5b
  5b4e54:	mov    eax,0x1
  5b4e59:	jmp    0x5b4e60
  5b4e5b:	mov    eax,0x0
  5b4e60:	test   al,al
  5b4e62:	je     0x5b4fd6
  5b4e68:	mov    rax,QWORD PTR [rbp-0xa8]
  5b4e6f:	add    rax,0x1c0
  5b4e75:	mov    esi,0x7b
  5b4e7a:	mov    rdi,rax
  5b4e7d:	call   0x60e6dc
  5b4e82:	mov    DWORD PTR [rbp-0x38],eax
  5b4e85:	cmp    DWORD PTR [rbp-0x38],0x0
  5b4e89:	je     0x5b4fd6
  5b4e8f:	mov    rax,QWORD PTR [rip+0x18d9632]        # 0x1e8e4c8
  5b4e96:	mov    eax,DWORD PTR [rax+0x1c]
  5b4e99:	lea    edx,[rax+0x12]
  5b4e9c:	mov    rax,QWORD PTR [rbp-0xa8]
  5b4ea3:	mov    DWORD PTR [rax+0x18d0],edx
  5b4ea9:	mov    eax,DWORD PTR [rbp-0xb0]
  5b4eaf:	mov    esi,eax
  5b4eb1:	mov    rax,QWORD PTR [rip+0x18d8a68]        # 0x1e8d920
  5b4eb8:	mov    rdi,rax
  5b4ebb:	call   0x5d739c
  5b4ec0:	mov    DWORD PTR [rbp-0xb0],eax
  5b4ec6:	mov    eax,DWORD PTR [rbp-0x38]
  5b4ec9:	mov    esi,eax
  5b4ecb:	mov    rax,QWORD PTR [rip+0x18d8a4e]        # 0x1e8d920
  5b4ed2:	mov    rdi,rax
  5b4ed5:	call   0x5d739c
  5b4eda:	mov    DWORD PTR [rbp-0x38],eax
  5b4edd:	mov    rax,QWORD PTR [rbp-0xa8]
  5b4ee4:	add    rax,0x1c0
  5b4eea:	mov    esi,0xbb
  5b4eef:	mov    rdi,rax
  5b4ef2:	call   0x4d483a
  5b4ef7:	movzx  edx,ax
  5b4efa:	mov    eax,DWORD PTR [rbp-0xb4]
  5b4f00:	sub    eax,edx
  5b4f02:	mov    DWORD PTR [rbp-0x34],eax
  5b4f05:	cmp    DWORD PTR [rbp-0x34],0x0
  5b4f09:	jg     0x5b4f12
  5b4f0b:	mov    DWORD PTR [rbp-0x34],0x1
  5b4f12:	mov    eax,DWORD PTR [rbp-0x34]
  5b4f15:	movzx  ecx,al
  5b4f18:	mov    eax,DWORD PTR [rbp-0xb0]
  5b4f1e:	movsx  edx,ax
  5b4f21:	mov    eax,DWORD PTR [rbp-0x38]
  5b4f24:	cwde
  5b4f25:	mov    rbx,QWORD PTR [rbp-0xa8]
  5b4f2c:	add    rbx,0x14d8
  5b4f33:	mov    esi,eax
  5b4f35:	mov    rdi,rbx
  5b4f38:	call   0x6b3e70
  5b4f3d:	mov    rax,QWORD PTR [rbp-0xa8]
  5b4f44:	add    rax,0x1c0
  5b4f4a:	mov    esi,0x7b
  5b4f4f:	mov    rdi,rax
  5b4f52:	call   0x60e794
  5b4f57:	mov    rax,QWORD PTR [rbp-0xa8]
  5b4f5e:	mov    rdi,rax
  5b4f61:	call   0x4b9f08
  5b4f66:	mov    edx,eax
  5b4f68:	mov    rax,QWORD PTR [rip+0x18d9559]        # 0x1e8e4c8
  5b4f6f:	mov    rax,QWORD PTR [rax+0x12a9e0]
  5b4f76:	mov    esi,edx
  5b4f78:	mov    rdi,rax
  5b4f7b:	call   0x4d4f3c
  5b4f80:	mov    QWORD PTR [rbp-0x30],rax
  5b4f84:	cmp    QWORD PTR [rbp-0x30],0x0
  5b4f89:	jne    0x5b4f95
  5b4f8b:	mov    eax,0x0
  5b4f90:	jmp    0x5b55ac
  5b4f95:	mov    eax,DWORD PTR [rbp-0x34]
  5b4f98:	movsx  ebx,al
  5b4f9b:	mov    eax,DWORD PTR [rbp-0xb0]
  5b4fa1:	movsx  ecx,ax
  5b4fa4:	mov    eax,DWORD PTR [rbp-0x38]
  5b4fa7:	movsx  edx,ax
  5b4faa:	mov    rax,QWORD PTR [rbp-0x30]
  5b4fae:	mov    eax,DWORD PTR [rax+0x2fc]
  5b4fb4:	mov    r8d,ebx
  5b4fb7:	mov    esi,eax
  5b4fb9:	mov    rax,QWORD PTR [rip+0x18d7a28]        # 0x1e8c9e8
  5b4fc0:	lea    rdi,[rax+0x2950]
  5b4fc7:	call   0x64ca3c
  5b4fcc:	mov    eax,0x1
  5b4fd1:	jmp    0x5b55ac
  5b4fd6:	mov    rax,QWORD PTR [rbp-0x88]
  5b4fdd:	add    rax,0x1c0
  5b4fe3:	mov    esi,0xa8
  5b4fe8:	mov    rdi,rax
  5b4feb:	call   0x4d483a
  5b4ff0:	and    eax,0x1
  5b4ff3:	test   al,al
  5b4ff5:	je     0x5b500c
  5b4ff7:	mov    edi,0x19
  5b4ffc:	call   0x4d4a00
  5b5001:	test   eax,eax
  5b5003:	je     0x5b500c
  5b5005:	mov    eax,0x1
  5b500a:	jmp    0x5b5011
  5b500c:	mov    eax,0x0
  5b5011:	test   al,al
  5b5013:	je     0x5b501f
  5b5015:	mov    eax,0x0
  5b501a:	jmp    0x5b55ac
  5b501f:	cmp    DWORD PTR [rbp-0xb8],0x0
  5b5026:	jne    0x5b504a
  5b5028:	mov    rax,QWORD PTR [rbp-0xa8]
  5b502f:	add    rax,0x1c0
  5b5035:	mov    esi,0xa8
  5b503a:	mov    rdi,rax
  5b503d:	call   0x4d483a
  5b5042:	sar    eax,0x6
  5b5045:	cmp    eax,0x3
  5b5048:	jne    0x5b5051
  5b504a:	mov    eax,0x1
  5b504f:	jmp    0x5b5056
  5b5051:	mov    eax,0x0
  5b5056:	test   al,al
  5b5058:	jne    0x5b52a8
  5b505e:	mov    rax,QWORD PTR [rbp-0x88]
  5b5065:	add    rax,0x1c0
  5b506b:	mov    esi,0xd9
  5b5070:	mov    rdi,rax
  5b5073:	call   0x4d483a
  5b5078:	mov    edi,eax
  5b507a:	call   0x4d4a00
  5b507f:	test   eax,eax
  5b5081:	jne    0x5b50b0
  5b5083:	mov    rax,QWORD PTR [rbp-0x98]
  5b508a:	mov    rax,QWORD PTR [rax]
  5b508d:	add    rax,0x10
  5b5091:	mov    rax,QWORD PTR [rax]
  5b5094:	mov    rdx,QWORD PTR [rbp-0x98]
  5b509b:	mov    esi,0xe
  5b50a0:	mov    rdi,rdx
  5b50a3:	call   rax
  5b50a5:	test   eax,eax
  5b50a7:	je     0x5b50b0
  5b50a9:	mov    eax,0x1
  5b50ae:	jmp    0x5b50b5
  5b50b0:	mov    eax,0x0
  5b50b5:	test   al,al
  5b50b7:	je     0x5b51fb
  5b50bd:	mov    rdx,QWORD PTR [rbp-0xa8]
  5b50c4:	mov    rcx,QWORD PTR [rbp-0x88]
  5b50cb:	mov    rax,QWORD PTR [rbp-0xa8]
  5b50d2:	mov    rsi,rcx
  5b50d5:	mov    rdi,rax
  5b50d8:	call   0x5cfbe0
  5b50dd:	mov    DWORD PTR [rbp-0x28],eax
  5b50e0:	mov    eax,DWORD PTR [rbp-0x28]
  5b50e3:	mov    edi,eax
  5b50e5:	call   0x4d4a00
  5b50ea:	test   eax,eax
  5b50ec:	sete   al
  5b50ef:	test   al,al
  5b50f1:	je     0x5b51fb
  5b50f7:	mov    rax,QWORD PTR [rbp-0xa8]
  5b50fe:	mov    rdi,rax
  5b5101:	call   0x4b9eee
  5b5106:	test   eax,eax
  5b5108:	je     0x5b5111
  5b510a:	mov    eax,0x6
  5b510f:	jmp    0x5b5116
  5b5111:	mov    eax,0x7
  5b5116:	mov    rbx,QWORD PTR [rbp-0xa8]
  5b511d:	mov    DWORD PTR [rsp],0x0
  5b5124:	mov    r9d,0x1
  5b512a:	mov    r8d,0x0
  5b5130:	mov    ecx,0x0
  5b5135:	mov    rdx,rax
  5b5138:	mov    esi,0xc
  5b513d:	mov    rdi,rbx
  5b5140:	call   0x5ab1b0
  5b5145:	mov    rax,QWORD PTR [rbp-0xa8]
  5b514c:	mov    eax,DWORD PTR [rax+0x140]
  5b5152:	test   eax,eax
  5b5154:	jne    0x5b51f1
  5b515a:	mov    edi,0x32
  5b515f:	call   0x4d4a00
  5b5164:	test   eax,eax
  5b5166:	setne  al
  5b5169:	test   al,al
  5b516b:	je     0x5b51b0
  5b516d:	mov    rax,QWORD PTR [rbp-0xa8]
  5b5174:	mov    DWORD PTR [rsp+0x10],0x0
  5b517c:	mov    DWORD PTR [rsp+0x8],0x0
  5b5184:	mov    DWORD PTR [rsp],0x0
  5b518b:	mov    r9d,0x0
  5b5191:	mov    r8d,0x0
  5b5197:	mov    ecx,0x0
  5b519c:	mov    edx,0x0
  5b51a1:	mov    esi,0x7
  5b51a6:	mov    rdi,rax
  5b51a9:	call   0x5aca52
  5b51ae:	jmp    0x5b51f1
  5b51b0:	mov    rax,QWORD PTR [rbp-0xa8]
  5b51b7:	mov    DWORD PTR [rsp+0x10],0x0
  5b51bf:	mov    DWORD PTR [rsp+0x8],0x0
  5b51c7:	mov    DWORD PTR [rsp],0x0
  5b51ce:	mov    r9d,0x0
  5b51d4:	mov    r8d,0x0
  5b51da:	mov    ecx,0x0
  5b51df:	mov    edx,0x0
  5b51e4:	mov    esi,0x6
  5b51e9:	mov    rdi,rax
  5b51ec:	call   0x5aca52
  5b51f1:	mov    eax,0x0
  5b51f6:	jmp    0x5b55ac
  5b51fb:	mov    rax,QWORD PTR [rbp-0xa8]
  5b5202:	add    rax,0x1c0
  5b5208:	mov    esi,0x181
  5b520d:	mov    rdi,rax
  5b5210:	call   0x4d483a
  5b5215:	mov    ebx,eax
  5b5217:	mov    rax,QWORD PTR [rbp-0x98]
  5b521e:	mov    rax,QWORD PTR [rax]
  5b5221:	add    rax,0x18
  5b5225:	mov    rax,QWORD PTR [rax]
  5b5228:	mov    edx,DWORD PTR [rbp-0xb4]
  5b522e:	mov    rcx,QWORD PTR [rbp-0x98]
  5b5235:	mov    esi,0x1
  5b523a:	mov    rdi,rcx
  5b523d:	call   rax
  5b523f:	and    eax,ebx
  5b5241:	test   eax,eax
  5b5243:	setne  al
  5b5246:	test   al,al
  5b5248:	je     0x5b52a9
  5b524a:	mov    rax,QWORD PTR [rbp-0xa8]
  5b5251:	mov    rdi,rax
  5b5254:	call   0x4b9eee
  5b5259:	test   eax,eax
  5b525b:	je     0x5b5264
  5b525d:	mov    eax,0x8
  5b5262:	jmp    0x5b5269
  5b5264:	mov    eax,0x9
  5b5269:	mov    DWORD PTR [rbp-0x24],eax
  5b526c:	mov    eax,DWORD PTR [rbp-0x24]
  5b526f:	mov    rdx,rax
  5b5272:	mov    rax,QWORD PTR [rbp-0xa8]
  5b5279:	mov    DWORD PTR [rsp],0x0
  5b5280:	mov    r9d,0x1
  5b5286:	mov    r8d,0x0
  5b528c:	mov    ecx,0x0
  5b5291:	mov    esi,0xc
  5b5296:	mov    rdi,rax
  5b5299:	call   0x5ab1b0
  5b529e:	mov    eax,0x0
  5b52a3:	jmp    0x5b55ac
  5b52a8:	nop
  5b52a9:	mov    rax,QWORD PTR [rbp-0x88]
  5b52b0:	mov    rdi,rax
  5b52b3:	call   0x4b9eee
  5b52b8:	test   eax,eax
  5b52ba:	je     0x5b52cd
  5b52bc:	mov    rax,QWORD PTR [rbp-0x88]
  5b52c3:	mov    rdi,rax
  5b52c6:	call   0x5ffb94
  5b52cb:	jmp    0x5b52dc
  5b52cd:	mov    rax,QWORD PTR [rbp-0x88]
  5b52d4:	mov    rdi,rax
  5b52d7:	call   0x5ce6fc
  5b52dc:	mov    QWORD PTR [rbp-0x80],rax
  5b52e0:	cmp    QWORD PTR [rbp-0x80],0x0
  5b52e5:	je     0x5b5327
  5b52e7:	mov    rsi,QWORD PTR [rbp-0xa8]
  5b52ee:	mov    rcx,QWORD PTR [rbp-0x88]
  5b52f5:	mov    edx,DWORD PTR [rbp-0xb4]
  5b52fb:	mov    ebx,DWORD PTR [rbp-0xb0]
  5b5301:	mov    rax,QWORD PTR [rbp-0x80]
  5b5305:	mov    DWORD PTR [rsp+0x8],0xffffffff
  5b530d:	mov    DWORD PTR [rsp],0xffffffff
  5b5314:	mov    r9d,0x9
  5b531a:	mov    r8,rsi
  5b531d:	mov    esi,ebx
  5b531f:	mov    rdi,rax
  5b5322:	call   0x4e03b2
  5b5327:	movzx  r8d,BYTE PTR [rbp-0xc0]
  5b532f:	mov    edi,DWORD PTR [rbp-0xbc]
  5b5335:	mov    ecx,DWORD PTR [rbp-0xb4]
  5b533b:	mov    edx,DWORD PTR [rbp-0xb0]
  5b5341:	mov    ebx,DWORD PTR [rbp-0xac]
  5b5347:	mov    rax,QWORD PTR [rbp-0xa8]
  5b534e:	mov    esi,DWORD PTR [rbp+0x28]
  5b5351:	mov    DWORD PTR [rsp],esi
  5b5354:	mov    r9d,r8d
  5b5357:	mov    r8d,edi
  5b535a:	mov    esi,ebx
  5b535c:	mov    rdi,rax
  5b535f:	call   0x5b5dfc
  5b5364:	cmp    DWORD PTR [rbp+0x18],0x0
  5b5368:	jle    0x5b53b6
  5b536a:	cmp    DWORD PTR [rbp+0x18],0xffff
  5b5371:	jg     0x5b53b6
  5b5373:	cmp    DWORD PTR [rbp+0x20],0x0
  5b5377:	jle    0x5b53b6
  5b5379:	cmp    DWORD PTR [rbp+0x20],0x14
  5b537d:	jg     0x5b53b6
  5b537f:	movzx  r8d,BYTE PTR [rbp-0xc0]
  5b5387:	mov    edi,DWORD PTR [rbp-0xbc]
  5b538d:	mov    ecx,DWORD PTR [rbp+0x20]
  5b5390:	mov    edx,DWORD PTR [rbp+0x18]
  5b5393:	mov    ebx,DWORD PTR [rbp-0xac]
  5b5399:	mov    rax,QWORD PTR [rbp-0xa8]
  5b53a0:	mov    esi,DWORD PTR [rbp+0x28]
  5b53a3:	mov    DWORD PTR [rsp],esi
  5b53a6:	mov    r9d,r8d
  5b53a9:	mov    r8d,edi
  5b53ac:	mov    esi,ebx
  5b53ae:	mov    rdi,rax
  5b53b1:	call   0x5b5dfc
  5b53b6:	cmp    QWORD PTR [rbp-0x80],0x0
  5b53bb:	je     0x5b53fd
  5b53bd:	mov    rsi,QWORD PTR [rbp-0xa8]
  5b53c4:	mov    rcx,QWORD PTR [rbp-0x88]
  5b53cb:	mov    edx,DWORD PTR [rbp-0xb4]
  5b53d1:	mov    ebx,DWORD PTR [rbp-0xb0]
  5b53d7:	mov    rax,QWORD PTR [rbp-0x80]
  5b53db:	mov    DWORD PTR [rsp+0x8],0xffffffff
  5b53e3:	mov    DWORD PTR [rsp],0xffffffff
  5b53ea:	mov    r9d,0x1
  5b53f0:	mov    r8,rsi
  5b53f3:	mov    esi,ebx
  5b53f5:	mov    rdi,rax
  5b53f8:	call   0x4e03b2
  5b53fd:	mov    rax,QWORD PTR [rbp-0xa8]
  5b5404:	mov    rdi,rax
  5b5407:	call   0x4b9eee
  5b540c:	test   eax,eax
  5b540e:	je     0x5b5421
  5b5410:	mov    rax,QWORD PTR [rbp-0xa8]
  5b5417:	mov    rdi,rax
  5b541a:	call   0x5ffb94
  5b541f:	jmp    0x5b5430
  5b5421:	mov    rax,QWORD PTR [rbp-0xa8]
  5b5428:	mov    rdi,rax
  5b542b:	call   0x5ce6fc
  5b5430:	mov    QWORD PTR [rbp-0x80],rax
  5b5434:	cmp    QWORD PTR [rbp-0x80],0x0
  5b5439:	je     0x5b55a7
  5b543f:	mov    rax,QWORD PTR [rbp-0xa8]
  5b5446:	mov    esi,0x7
  5b544b:	mov    rdi,rax
  5b544e:	call   0x4d4906
  5b5453:	test   eax,eax
  5b5455:	je     0x5b546e
  5b5457:	mov    rax,QWORD PTR [rbp-0x88]
  5b545e:	cmp    rax,QWORD PTR [rbp-0xa8]
  5b5465:	je     0x5b546e
  5b5467:	mov    eax,0x1
  5b546c:	jmp    0x5b5473
  5b546e:	mov    eax,0x0
  5b5473:	test   al,al
  5b5475:	je     0x5b5557
  5b547b:	mov    rax,QWORD PTR [rbp-0xa8]
  5b5482:	mov    rdi,rax
  5b5485:	call   0x5d74f8
  5b548a:	mov    QWORD PTR [rbp-0x20],rax
  5b548e:	cmp    QWORD PTR [rbp-0x20],0x0
  5b5493:	je     0x5b5557
  5b5499:	mov    rax,QWORD PTR [rbp-0xa8]
  5b54a0:	movzx  eax,WORD PTR [rax+0x1388]
  5b54a7:	cwde
  5b54a8:	mov    DWORD PTR [rbp-0x14],eax
  5b54ab:	mov    rax,QWORD PTR [rbp-0xa8]
  5b54b2:	movzx  eax,BYTE PTR [rax+0x13a0]
  5b54b9:	cmp    al,0x1
  5b54bb:	jne    0x5b54de
  5b54bd:	mov    rax,QWORD PTR [rbp-0x20]
  5b54c1:	mov    rax,QWORD PTR [rax]
  5b54c4:	add    rax,0x10
  5b54c8:	mov    rax,QWORD PTR [rax]
  5b54cb:	mov    rdx,QWORD PTR [rbp-0x20]
  5b54cf:	mov    esi,0x16
  5b54d4:	mov    rdi,rdx
  5b54d7:	call   rax
  5b54d9:	mov    DWORD PTR [rbp-0x14],eax
  5b54dc:	jmp    0x5b550f
  5b54de:	mov    rax,QWORD PTR [rbp-0xa8]
  5b54e5:	movzx  eax,BYTE PTR [rax+0x13a0]
  5b54ec:	cmp    al,0x2
  5b54ee:	jne    0x5b550f
  5b54f0:	mov    rax,QWORD PTR [rbp-0x20]
  5b54f4:	mov    rax,QWORD PTR [rax]
  5b54f7:	add    rax,0x10
  5b54fb:	mov    rax,QWORD PTR [rax]
  5b54fe:	mov    rdx,QWORD PTR [rbp-0x20]
  5b5502:	mov    esi,0x17
  5b5507:	mov    rdi,rdx
  5b550a:	call   rax
  5b550c:	mov    DWORD PTR [rbp-0x14],eax
  5b550f:	mov    rax,QWORD PTR [rbp-0xa8]
  5b5516:	movzx  eax,BYTE PTR [rax+0x138a]
  5b551d:	movsx  edx,al
  5b5520:	mov    rsi,QWORD PTR [rbp-0x88]
  5b5527:	mov    rcx,QWORD PTR [rbp-0xa8]
  5b552e:	mov    ebx,DWORD PTR [rbp-0x14]
  5b5531:	mov    rax,QWORD PTR [rbp-0x80]
  5b5535:	mov    DWORD PTR [rsp+0x8],0xffffffff
  5b553d:	mov    DWORD PTR [rsp],0xffffffff
  5b5544:	mov    r9d,0x6
  5b554a:	mov    r8,rsi
  5b554d:	mov    esi,ebx
  5b554f:	mov    rdi,rax
  5b5552:	call   0x4e03b2
  5b5557:	mov    rax,QWORD PTR [rbp-0x88]
  5b555e:	cmp    rax,QWORD PTR [rbp-0xa8]
  5b5565:	je     0x5b55a7
  5b5567:	mov    rsi,QWORD PTR [rbp-0x88]
  5b556e:	mov    rcx,QWORD PTR [rbp-0xa8]
  5b5575:	mov    edx,DWORD PTR [rbp-0xb4]
  5b557b:	mov    ebx,DWORD PTR [rbp-0xb0]
  5b5581:	mov    rax,QWORD PTR [rbp-0x80]
  5b5585:	mov    DWORD PTR [rsp+0x8],0xffffffff
  5b558d:	mov    DWORD PTR [rsp],0xffffffff
  5b5594:	mov    r9d,0x7
  5b559a:	mov    r8,rsi
  5b559d:	mov    esi,ebx
  5b559f:	mov    rdi,rax
  5b55a2:	call   0x4e03b2
  5b55a7:	mov    eax,0x1
  5b55ac:	add    rsp,0xd8
  5b55b3:	pop    rbx
  5b55b4:	leave
  5b55b5:	ret


# ARCHIVE ENTRY: evidence/function-5b5670.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000005b5670 <.data+0x1b5670>:
  5b5670:	push   rbp
  5b5671:	mov    rbp,rsp
  5b5674:	push   rbx
  5b5675:	sub    rsp,0x68
  5b5679:	mov    QWORD PTR [rbp-0x58],rdi
  5b567d:	mov    QWORD PTR [rbp-0x60],rsi
  5b5681:	mov    DWORD PTR [rbp-0x64],edx
  5b5684:	mov    DWORD PTR [rbp-0x68],ecx
  5b5687:	mov    DWORD PTR [rbp-0x6c],r8d
  5b568b:	mov    DWORD PTR [rbp-0x70],r9d
  5b568f:	mov    DWORD PTR [rbp-0x40],0x0
  5b5696:	jmp    0x5b5de4
  5b569b:	mov    rax,QWORD PTR [rbp-0x58]
  5b569f:	add    rax,0x1c0
  5b56a5:	mov    esi,0x12
  5b56aa:	mov    rdi,rax
  5b56ad:	call   0x4d483a
  5b56b2:	mov    DWORD PTR [rbp-0x3c],eax
  5b56b5:	mov    rax,QWORD PTR [rbp-0x58]
  5b56b9:	add    rax,0x1c0
  5b56bf:	mov    esi,0x15
  5b56c4:	mov    rdi,rax
  5b56c7:	call   0x4d483a
  5b56cc:	mov    DWORD PTR [rbp-0x38],eax
  5b56cf:	mov    rax,QWORD PTR [rbp-0x58]
  5b56d3:	add    rax,0x1c0
  5b56d9:	mov    esi,0x13
  5b56de:	mov    rdi,rax
  5b56e1:	call   0x4d483a
  5b56e6:	mov    DWORD PTR [rbp-0x34],eax
  5b56e9:	mov    rax,QWORD PTR [rbp-0x58]
  5b56ed:	add    rax,0x1c0
  5b56f3:	mov    esi,0x14
  5b56f8:	mov    rdi,rax
  5b56fb:	call   0x4d483a
  5b5700:	mov    DWORD PTR [rbp-0x30],eax
  5b5703:	mov    rax,QWORD PTR [rbp-0x58]
  5b5707:	add    rax,0x1c0
  5b570d:	mov    esi,0x16
  5b5712:	mov    rdi,rax
  5b5715:	call   0x4d483a
  5b571a:	mov    DWORD PTR [rbp-0x2c],eax
  5b571d:	mov    rax,QWORD PTR [rbp-0x58]
  5b5721:	mov    eax,DWORD PTR [rax+0x15c]
  5b5727:	cmp    eax,0xd
  5b572a:	je     0x5b573f
  5b572c:	mov    rax,QWORD PTR [rbp-0x58]
  5b5730:	mov    eax,DWORD PTR [rax+0x15c]
  5b5736:	cmp    eax,0x7
  5b5739:	jne    0x5b581c
  5b573f:	mov    rax,QWORD PTR [rbp-0x58]
  5b5743:	mov    edx,DWORD PTR [rax+0xe8]
  5b5749:	mov    rax,QWORD PTR [rip+0x18d8d78]        # 0x1e8e4c8
  5b5750:	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b5757:	mov    esi,edx
  5b5759:	mov    rdi,rax
  5b575c:	call   0x4bb42e
  5b5761:	mov    QWORD PTR [rbp-0x20],rax
  5b5765:	cmp    QWORD PTR [rbp-0x20],0x0
  5b576a:	je     0x5b578d
  5b576c:	mov    rax,QWORD PTR [rbp-0x20]
  5b5770:	mov    rdi,rax
  5b5773:	call   0x4b9eca
  5b5778:	mov    rdx,QWORD PTR [rbp-0x58]
  5b577c:	mov    edx,DWORD PTR [rdx+0xec]
  5b5782:	cmp    eax,edx
  5b5784:	jne    0x5b578d
  5b5786:	mov    eax,0x1
  5b578b:	jmp    0x5b5792
  5b578d:	mov    eax,0x0
  5b5792:	test   al,al
  5b5794:	je     0x5b581c
  5b579a:	mov    rax,QWORD PTR [rbp-0x20]
  5b579e:	add    rax,0x1c0
  5b57a4:	mov    esi,0x12
  5b57a9:	mov    rdi,rax
  5b57ac:	call   0x4d483a
  5b57b1:	mov    DWORD PTR [rbp-0x3c],eax
  5b57b4:	mov    rax,QWORD PTR [rbp-0x20]
  5b57b8:	add    rax,0x1c0
  5b57be:	mov    esi,0x15
  5b57c3:	mov    rdi,rax
  5b57c6:	call   0x4d483a
  5b57cb:	mov    DWORD PTR [rbp-0x38],eax
  5b57ce:	mov    rax,QWORD PTR [rbp-0x20]
  5b57d2:	add    rax,0x1c0
  5b57d8:	mov    esi,0x13
  5b57dd:	mov    rdi,rax
  5b57e0:	call   0x4d483a
  5b57e5:	mov    DWORD PTR [rbp-0x34],eax
  5b57e8:	mov    rax,QWORD PTR [rbp-0x20]
  5b57ec:	add    rax,0x1c0
  5b57f2:	mov    esi,0x14
  5b57f7:	mov    rdi,rax
  5b57fa:	call   0x4d483a
  5b57ff:	mov    DWORD PTR [rbp-0x30],eax
  5b5802:	mov    rax,QWORD PTR [rbp-0x20]
  5b5806:	add    rax,0x1c0
  5b580c:	mov    esi,0x16
  5b5811:	mov    rdi,rax
  5b5814:	call   0x4d483a
  5b5819:	mov    DWORD PTR [rbp-0x2c],eax
  5b581c:	mov    eax,DWORD PTR [rbp-0x40]
  5b581f:	movsxd rdx,eax
  5b5822:	mov    rax,rdx
  5b5825:	shl    rax,0x3
  5b5829:	add    rax,rdx
  5b582c:	shl    rax,0x3
  5b5830:	mov    rbx,rax
  5b5833:	add    rbx,QWORD PTR [rbp-0x60]
  5b5837:	mov    eax,DWORD PTR [rbp-0x40]
  5b583a:	movsxd rdx,eax
  5b583d:	mov    rax,rdx
  5b5840:	shl    rax,0x3
  5b5844:	add    rax,rdx
  5b5847:	shl    rax,0x3
  5b584b:	add    rax,QWORD PTR [rbp-0x60]
  5b584f:	mov    eax,DWORD PTR [rax+0x30]
  5b5852:	mov    ecx,eax
  5b5854:	imul   ecx,DWORD PTR [rbp-0x68]
  5b5858:	mov    edx,0x51eb851f
  5b585d:	mov    eax,ecx
  5b585f:	imul   edx
  5b5861:	sar    edx,0x5
  5b5864:	mov    eax,ecx
  5b5866:	sar    eax,0x1f
  5b5869:	mov    ecx,edx
  5b586b:	sub    ecx,eax
  5b586d:	mov    eax,ecx
  5b586f:	cvtsi2sd xmm1,eax
  5b5873:	cvtsi2sd xmm2,DWORD PTR [rbp+0x18]
  5b5878:	mov    eax,DWORD PTR [rbp-0x40]
  5b587b:	movsxd rdx,eax
  5b587e:	mov    rax,rdx
  5b5881:	shl    rax,0x3
  5b5885:	add    rax,rdx
  5b5888:	shl    rax,0x3
  5b588c:	add    rax,QWORD PTR [rbp-0x60]
  5b5890:	mov    eax,DWORD PTR [rax+0x34]
  5b5893:	cvtsi2sd xmm0,eax
  5b5897:	mulsd  xmm0,xmm2
  5b589b:	movsd  xmm2,QWORD PTR [rip+0xdde11d]        # 0x13939c0
  5b58a3:	divsd  xmm0,xmm2
  5b58a7:	movsd  xmm2,QWORD PTR [rip+0xdde109]        # 0x13939b8
  5b58af:	addsd  xmm2,xmm0
  5b58b3:	mov    eax,DWORD PTR [rbp-0x40]
  5b58b6:	movsxd rdx,eax
  5b58b9:	mov    rax,rdx
  5b58bc:	shl    rax,0x3
  5b58c0:	add    rax,rdx
  5b58c3:	shl    rax,0x3
  5b58c7:	add    rax,QWORD PTR [rbp-0x60]
  5b58cb:	mov    eax,DWORD PTR [rax+0x14]
  5b58ce:	mov    ecx,eax
  5b58d0:	imul   ecx,DWORD PTR [rbp-0x3c]
  5b58d4:	mov    edx,0x51eb851f
  5b58d9:	mov    eax,ecx
  5b58db:	imul   edx
  5b58dd:	sar    edx,0x5
  5b58e0:	mov    eax,ecx
  5b58e2:	sar    eax,0x1f
  5b58e5:	mov    esi,edx
  5b58e7:	sub    esi,eax
  5b58e9:	mov    eax,DWORD PTR [rbp-0x40]
  5b58ec:	movsxd rdx,eax
  5b58ef:	mov    rax,rdx
  5b58f2:	shl    rax,0x3
  5b58f6:	add    rax,rdx
  5b58f9:	shl    rax,0x3
  5b58fd:	add    rax,QWORD PTR [rbp-0x60]
  5b5901:	mov    eax,DWORD PTR [rax+0x18]
  5b5904:	mov    ecx,eax
  5b5906:	imul   ecx,DWORD PTR [rbp-0x38]
  5b590a:	mov    edx,0x51eb851f
  5b590f:	mov    eax,ecx
  5b5911:	imul   edx
  5b5913:	sar    edx,0x5
  5b5916:	mov    eax,ecx
  5b5918:	sar    eax,0x1f
  5b591b:	mov    ecx,edx
  5b591d:	sub    ecx,eax
  5b591f:	mov    eax,ecx
  5b5921:	add    esi,eax
  5b5923:	mov    eax,DWORD PTR [rbp-0x40]
  5b5926:	movsxd rdx,eax
  5b5929:	mov    rax,rdx
  5b592c:	shl    rax,0x3
  5b5930:	add    rax,rdx
  5b5933:	shl    rax,0x3
  5b5937:	add    rax,QWORD PTR [rbp-0x60]
  5b593b:	mov    eax,DWORD PTR [rax+0x1c]
  5b593e:	mov    ecx,eax
  5b5940:	imul   ecx,DWORD PTR [rbp-0x34]
  5b5944:	mov    edx,0x51eb851f
  5b5949:	mov    eax,ecx
  5b594b:	imul   edx
  5b594d:	sar    edx,0x5
  5b5950:	mov    eax,ecx
  5b5952:	sar    eax,0x1f
  5b5955:	mov    ecx,edx
  5b5957:	sub    ecx,eax
  5b5959:	mov    eax,ecx
  5b595b:	add    esi,eax
  5b595d:	mov    eax,DWORD PTR [rbp-0x40]
  5b5960:	movsxd rdx,eax
  5b5963:	mov    rax,rdx
  5b5966:	shl    rax,0x3
  5b596a:	add    rax,rdx
  5b596d:	shl    rax,0x3
  5b5971:	add    rax,QWORD PTR [rbp-0x60]
  5b5975:	mov    eax,DWORD PTR [rax+0x20]
  5b5978:	mov    ecx,eax
  5b597a:	imul   ecx,DWORD PTR [rbp-0x30]
  5b597e:	mov    edx,0x51eb851f
  5b5983:	mov    eax,ecx
  5b5985:	imul   edx
  5b5987:	sar    edx,0x5
  5b598a:	mov    eax,ecx
  5b598c:	sar    eax,0x1f
  5b598f:	mov    ecx,edx
  5b5991:	sub    ecx,eax
  5b5993:	mov    eax,ecx
  5b5995:	add    esi,eax
  5b5997:	mov    eax,DWORD PTR [rbp-0x40]
  5b599a:	movsxd rdx,eax
  5b599d:	mov    rax,rdx
  5b59a0:	shl    rax,0x3
  5b59a4:	add    rax,rdx
  5b59a7:	shl    rax,0x3
  5b59ab:	add    rax,QWORD PTR [rbp-0x60]
  5b59af:	mov    eax,DWORD PTR [rax+0x24]
  5b59b2:	mov    ecx,eax
  5b59b4:	imul   ecx,DWORD PTR [rbp-0x2c]
  5b59b8:	mov    edx,0x51eb851f
  5b59bd:	mov    eax,ecx
  5b59bf:	imul   edx
  5b59c1:	sar    edx,0x5
  5b59c4:	mov    eax,ecx
  5b59c6:	sar    eax,0x1f
  5b59c9:	mov    ecx,edx
  5b59cb:	sub    ecx,eax
  5b59cd:	mov    eax,ecx
  5b59cf:	lea    eax,[rsi+rax*1]
  5b59d2:	cvtsi2sd xmm0,eax
  5b59d6:	mulsd  xmm0,xmm2
  5b59da:	addsd  xmm1,xmm0
  5b59de:	mov    eax,DWORD PTR [rbp-0x40]
  5b59e1:	movsxd rdx,eax
  5b59e4:	mov    rax,rdx
  5b59e7:	shl    rax,0x3
  5b59eb:	add    rax,rdx
  5b59ee:	shl    rax,0x3
  5b59f2:	add    rax,QWORD PTR [rbp-0x60]
  5b59f6:	mov    eax,DWORD PTR [rax+0x28]
  5b59f9:	mov    ecx,eax
  5b59fb:	imul   ecx,DWORD PTR [rbp-0x6c]
  5b59ff:	mov    edx,0x51eb851f
  5b5a04:	mov    eax,ecx
  5b5a06:	imul   edx
  5b5a08:	sar    edx,0x5
  5b5a0b:	mov    eax,ecx
  5b5a0d:	sar    eax,0x1f
  5b5a10:	mov    ecx,edx
  5b5a12:	sub    ecx,eax
  5b5a14:	mov    eax,ecx
  5b5a16:	cvtsi2sd xmm0,eax
  5b5a1a:	addsd  xmm1,xmm0
  5b5a1e:	mov    eax,DWORD PTR [rbp-0x40]
  5b5a21:	movsxd rdx,eax
  5b5a24:	mov    rax,rdx
  5b5a27:	shl    rax,0x3
  5b5a2b:	add    rax,rdx
  5b5a2e:	shl    rax,0x3
  5b5a32:	add    rax,QWORD PTR [rbp-0x60]
  5b5a36:	mov    eax,DWORD PTR [rax+0x38]
  5b5a39:	cvtsi2sd xmm0,eax
  5b5a3d:	addsd  xmm0,xmm1
  5b5a41:	cvttsd2si eax,xmm0
  5b5a45:	mov    DWORD PTR [rbx+0x44],eax
  5b5a48:	mov    DWORD PTR [rbp-0x28],0x0
  5b5a4f:	cmp    DWORD PTR [rbp+0x28],0x0
  5b5a53:	jne    0x5b5a5c
  5b5a55:	mov    DWORD PTR [rbp-0x28],0x2
  5b5a5c:	mov    eax,DWORD PTR [rbp-0x40]
  5b5a5f:	movsxd rdx,eax
  5b5a62:	mov    rax,rdx
  5b5a65:	shl    rax,0x3
  5b5a69:	add    rax,rdx
  5b5a6c:	shl    rax,0x3
  5b5a70:	mov    rbx,rax
  5b5a73:	add    rbx,QWORD PTR [rbp-0x60]
  5b5a77:	mov    eax,DWORD PTR [rbp-0x40]
  5b5a7a:	movsxd rdx,eax
  5b5a7d:	mov    rax,rdx
  5b5a80:	shl    rax,0x3
  5b5a84:	add    rax,rdx
  5b5a87:	shl    rax,0x3
  5b5a8b:	add    rax,QWORD PTR [rbp-0x60]
  5b5a8f:	mov    ecx,DWORD PTR [rax+0x44]
  5b5a92:	mov    eax,DWORD PTR [rbp-0x40]
  5b5a95:	movsxd rdx,eax
  5b5a98:	mov    rax,rdx
  5b5a9b:	shl    rax,0x3
  5b5a9f:	add    rax,rdx
  5b5aa2:	shl    rax,0x3
  5b5aa6:	add    rax,QWORD PTR [rbp-0x60]
  5b5aaa:	mov    edx,DWORD PTR [rax+0x3c]
  5b5aad:	mov    rax,QWORD PTR [rbp-0x58]
  5b5ab1:	lea    rdi,[rax+0x1928]
  5b5ab8:	mov    eax,DWORD PTR [rbp-0x28]
  5b5abb:	mov    r8d,ecx
  5b5abe:	mov    ecx,edx
  5b5ac0:	mov    edx,eax
  5b5ac2:	mov    esi,DWORD PTR [rbp+0x10]
  5b5ac5:	call   0xcc214e
  5b5aca:	mov    DWORD PTR [rbx+0x44],eax
  5b5acd:	mov    eax,DWORD PTR [rbp-0x40]
  5b5ad0:	movsxd rdx,eax
  5b5ad3:	mov    rax,rdx
  5b5ad6:	shl    rax,0x3
  5b5ada:	add    rax,rdx
  5b5add:	shl    rax,0x3
  5b5ae1:	add    rax,QWORD PTR [rbp-0x60]
  5b5ae5:	mov    eax,DWORD PTR [rax+0x2c]
  5b5ae8:	mov    DWORD PTR [rbp-0x44],eax
  5b5aeb:	mov    eax,DWORD PTR [rbp-0x44]
  5b5aee:	test   eax,eax
  5b5af0:	jle    0x5b5b82
  5b5af6:	mov    ecx,DWORD PTR [rbp-0x44]
  5b5af9:	mov    eax,DWORD PTR [rbp-0x40]
  5b5afc:	movsxd rdx,eax
  5b5aff:	mov    rax,rdx
  5b5b02:	shl    rax,0x3
  5b5b06:	add    rax,rdx
  5b5b09:	shl    rax,0x3
  5b5b0d:	add    rax,QWORD PTR [rbp-0x60]
  5b5b11:	mov    edx,DWORD PTR [rax+0x3c]
  5b5b14:	mov    rax,QWORD PTR [rbp-0x58]
  5b5b18:	lea    rbx,[rax+0x1928]
  5b5b1f:	mov    eax,DWORD PTR [rbp-0x28]
  5b5b22:	mov    r8d,ecx
  5b5b25:	mov    ecx,edx
  5b5b27:	mov    edx,eax
  5b5b29:	mov    esi,DWORD PTR [rbp+0x10]
  5b5b2c:	mov    rdi,rbx
  5b5b2f:	call   0xcc214e
  5b5b34:	mov    DWORD PTR [rbp-0x44],eax
  5b5b37:	mov    eax,DWORD PTR [rbp-0x40]
  5b5b3a:	movsxd rdx,eax
  5b5b3d:	mov    rax,rdx
  5b5b40:	shl    rax,0x3
  5b5b44:	add    rax,rdx
  5b5b47:	shl    rax,0x3
  5b5b4b:	mov    rbx,rax
  5b5b4e:	add    rbx,QWORD PTR [rbp-0x60]
  5b5b52:	mov    eax,DWORD PTR [rbp-0x40]
  5b5b55:	movsxd rdx,eax
  5b5b58:	mov    rax,rdx
  5b5b5b:	shl    rax,0x3
  5b5b5f:	add    rax,rdx
  5b5b62:	shl    rax,0x3
  5b5b66:	add    rax,QWORD PTR [rbp-0x60]
  5b5b6a:	lea    rdx,[rax+0x44]
  5b5b6e:	lea    rax,[rbp-0x44]
  5b5b72:	mov    rsi,rax
  5b5b75:	mov    rdi,rdx
  5b5b78:	call   0x5d816b
  5b5b7d:	mov    eax,DWORD PTR [rax]
  5b5b7f:	mov    DWORD PTR [rbx+0x44],eax
  5b5b82:	mov    DWORD PTR [rbp-0x24],0x0
  5b5b89:	mov    rax,QWORD PTR [rbp-0x58]
  5b5b8d:	mov    eax,DWORD PTR [rax+0x15c]
  5b5b93:	cmp    eax,0xd
  5b5b96:	je     0x5b5bc3
  5b5b98:	mov    rax,QWORD PTR [rbp-0x58]
  5b5b9c:	movzx  eax,WORD PTR [rax+0xd6]
  5b5ba3:	cwde
  5b5ba4:	sub    eax,DWORD PTR [rbp-0x70]
  5b5ba7:	mov    DWORD PTR [rbp-0x24],eax
  5b5baa:	cmp    DWORD PTR [rbp-0x24],0x0
  5b5bae:	jns    0x5b5bc3
  5b5bb0:	mov    eax,DWORD PTR [rbp+0x20]
  5b5bb3:	add    DWORD PTR [rbp-0x24],eax
  5b5bb6:	cmp    DWORD PTR [rbp-0x24],0x0
  5b5bba:	jle    0x5b5bc3
  5b5bbc:	mov    DWORD PTR [rbp-0x24],0x0
  5b5bc3:	mov    eax,DWORD PTR [rbp-0x40]
  5b5bc6:	movsxd rdx,eax
  5b5bc9:	mov    rax,rdx
  5b5bcc:	shl    rax,0x3
  5b5bd0:	add    rax,rdx
  5b5bd3:	shl    rax,0x3
  5b5bd7:	mov    rbx,rax
  5b5bda:	add    rbx,QWORD PTR [rbp-0x60]
  5b5bde:	mov    eax,DWORD PTR [rbp-0x40]
  5b5be1:	movsxd rdx,eax
  5b5be4:	mov    rax,rdx
  5b5be7:	shl    rax,0x3
  5b5beb:	add    rax,rdx
  5b5bee:	shl    rax,0x3
  5b5bf2:	add    rax,QWORD PTR [rbp-0x60]
  5b5bf6:	mov    eax,DWORD PTR [rax]
  5b5bf8:	mov    ecx,eax
  5b5bfa:	imul   ecx,DWORD PTR [rbp-0x68]
  5b5bfe:	mov    edx,0x51eb851f
  5b5c03:	mov    eax,ecx
  5b5c05:	imul   edx
  5b5c07:	sar    edx,0x5
  5b5c0a:	mov    eax,ecx
  5b5c0c:	sar    eax,0x1f
  5b5c0f:	mov    ecx,edx
  5b5c11:	sub    ecx,eax
  5b5c13:	mov    eax,DWORD PTR [rbp-0x40]
  5b5c16:	movsxd rdx,eax
  5b5c19:	mov    rax,rdx
  5b5c1c:	shl    rax,0x3
  5b5c20:	add    rax,rdx
  5b5c23:	shl    rax,0x3
  5b5c27:	add    rax,QWORD PTR [rbp-0x60]
  5b5c2b:	mov    eax,DWORD PTR [rax+0x4]
  5b5c2e:	imul   eax,DWORD PTR [rbp-0x24]
  5b5c32:	lea    esi,[rcx+rax*1]
  5b5c35:	mov    eax,DWORD PTR [rbp-0x40]
  5b5c38:	movsxd rdx,eax
  5b5c3b:	mov    rax,rdx
  5b5c3e:	shl    rax,0x3
  5b5c42:	add    rax,rdx
  5b5c45:	shl    rax,0x3
  5b5c49:	add    rax,QWORD PTR [rbp-0x60]
  5b5c4d:	mov    eax,DWORD PTR [rax+0x8]
  5b5c50:	mov    ecx,eax
  5b5c52:	imul   ecx,DWORD PTR [rbp+0x18]
  5b5c56:	mov    edx,0x51eb851f
  5b5c5b:	mov    eax,ecx
  5b5c5d:	imul   edx
  5b5c5f:	sar    edx,0x5
  5b5c62:	mov    eax,ecx
  5b5c64:	sar    eax,0x1f
  5b5c67:	mov    ecx,edx
  5b5c69:	sub    ecx,eax
  5b5c6b:	mov    eax,ecx
  5b5c6d:	lea    ecx,[rsi+rax*1]
  5b5c70:	mov    eax,DWORD PTR [rbp-0x40]
  5b5c73:	movsxd rdx,eax
  5b5c76:	mov    rax,rdx
  5b5c79:	shl    rax,0x3
  5b5c7d:	add    rax,rdx
  5b5c80:	shl    rax,0x3
  5b5c84:	add    rax,QWORD PTR [rbp-0x60]
  5b5c88:	mov    eax,DWORD PTR [rax+0xc]
  5b5c8b:	imul   ecx,eax
  5b5c8e:	mov    edx,0x51eb851f
  5b5c93:	mov    eax,ecx
  5b5c95:	imul   edx
  5b5c97:	sar    edx,0x5
  5b5c9a:	mov    eax,ecx
  5b5c9c:	sar    eax,0x1f
  5b5c9f:	mov    ecx,edx
  5b5ca1:	sub    ecx,eax
  5b5ca3:	mov    eax,DWORD PTR [rbp-0x40]
  5b5ca6:	movsxd rdx,eax
  5b5ca9:	mov    rax,rdx
  5b5cac:	shl    rax,0x3
  5b5cb0:	add    rax,rdx
  5b5cb3:	shl    rax,0x3
  5b5cb7:	add    rax,QWORD PTR [rbp-0x60]
  5b5cbb:	mov    eax,DWORD PTR [rax+0x10]
  5b5cbe:	lea    eax,[rcx+rax*1]
  5b5cc1:	mov    DWORD PTR [rbx+0x40],eax
  5b5cc4:	mov    rax,QWORD PTR [rbp-0x58]
  5b5cc8:	mov    eax,DWORD PTR [rax+0x15c]
  5b5cce:	cmp    eax,0xd
  5b5cd1:	jne    0x5b5da2
  5b5cd7:	mov    rax,QWORD PTR [rbp-0x58]
  5b5cdb:	mov    edx,DWORD PTR [rax+0xe8]
  5b5ce1:	mov    rax,QWORD PTR [rip+0x18d87e0]        # 0x1e8e4c8
  5b5ce8:	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b5cef:	mov    esi,edx
  5b5cf1:	mov    rdi,rax
  5b5cf4:	call   0x4bb42e
  5b5cf9:	mov    QWORD PTR [rbp-0x18],rax
  5b5cfd:	cmp    QWORD PTR [rbp-0x18],0x0
  5b5d02:	je     0x5b5d25
  5b5d04:	mov    rax,QWORD PTR [rbp-0x18]
  5b5d08:	mov    rdi,rax
  5b5d0b:	call   0x4b9eca
  5b5d10:	mov    rdx,QWORD PTR [rbp-0x58]
  5b5d14:	mov    edx,DWORD PTR [rdx+0xec]
  5b5d1a:	cmp    eax,edx
  5b5d1c:	jne    0x5b5d25
  5b5d1e:	mov    eax,0x1
  5b5d23:	jmp    0x5b5d2a
  5b5d25:	mov    eax,0x0
  5b5d2a:	test   al,al
  5b5d2c:	je     0x5b5d40
  5b5d2e:	mov    rax,QWORD PTR [rbp-0x18]
  5b5d32:	movzx  eax,WORD PTR [rax+0xd6]
  5b5d39:	cwde
  5b5d3a:	sub    eax,DWORD PTR [rbp-0x70]
  5b5d3d:	mov    DWORD PTR [rbp-0x24],eax
  5b5d40:	cmp    DWORD PTR [rbp-0x24],0x0
  5b5d44:	jns    0x5b5d59
  5b5d46:	mov    eax,DWORD PTR [rbp+0x20]
  5b5d49:	add    DWORD PTR [rbp-0x24],eax
  5b5d4c:	cmp    DWORD PTR [rbp-0x24],0x0
  5b5d50:	jle    0x5b5d59
  5b5d52:	mov    DWORD PTR [rbp-0x24],0x0
  5b5d59:	mov    eax,DWORD PTR [rbp-0x40]
  5b5d5c:	movsxd rdx,eax
  5b5d5f:	mov    rax,rdx
  5b5d62:	shl    rax,0x3
  5b5d66:	add    rax,rdx
  5b5d69:	shl    rax,0x3
  5b5d6d:	mov    rcx,rax
  5b5d70:	add    rcx,QWORD PTR [rbp-0x60]
  5b5d74:	mov    eax,DWORD PTR [rbp-0x40]
  5b5d77:	movsxd rdx,eax
  5b5d7a:	mov    rax,rdx
  5b5d7d:	shl    rax,0x3
  5b5d81:	add    rax,rdx
  5b5d84:	shl    rax,0x3
  5b5d88:	add    rax,QWORD PTR [rbp-0x60]
  5b5d8c:	mov    ebx,DWORD PTR [rax+0x40]
  5b5d8f:	mov    edx,DWORD PTR [rbp-0x24]
  5b5d92:	mov    eax,edx
  5b5d94:	shl    eax,0x2
  5b5d97:	add    eax,edx
  5b5d99:	shl    eax,0x2
  5b5d9c:	lea    eax,[rbx+rax*1]
  5b5d9f:	mov    DWORD PTR [rcx+0x40],eax
  5b5da2:	mov    eax,DWORD PTR [rbp-0x40]
  5b5da5:	movsxd rdx,eax
  5b5da8:	mov    rax,rdx
  5b5dab:	shl    rax,0x3
  5b5daf:	add    rax,rdx
  5b5db2:	shl    rax,0x3
  5b5db6:	add    rax,QWORD PTR [rbp-0x60]
  5b5dba:	mov    eax,DWORD PTR [rax+0x40]
  5b5dbd:	test   eax,eax
  5b5dbf:	jns    0x5b5de0
  5b5dc1:	mov    eax,DWORD PTR [rbp-0x40]
  5b5dc4:	movsxd rdx,eax
  5b5dc7:	mov    rax,rdx
  5b5dca:	shl    rax,0x3
  5b5dce:	add    rax,rdx
  5b5dd1:	shl    rax,0x3
  5b5dd5:	add    rax,QWORD PTR [rbp-0x60]
  5b5dd9:	mov    DWORD PTR [rax+0x40],0x0
  5b5de0:	add    DWORD PTR [rbp-0x40],0x1
  5b5de4:	mov    eax,DWORD PTR [rbp-0x40]
  5b5de7:	cmp    eax,DWORD PTR [rbp-0x64]
  5b5dea:	setl   al
  5b5ded:	test   al,al
  5b5def:	jne    0x5b569b
  5b5df5:	add    rsp,0x68
  5b5df9:	pop    rbx
  5b5dfa:	leave
  5b5dfb:	ret


# ARCHIVE ENTRY: evidence/function-5c5d52.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000005c5d52 <.data+0x1c5d52>:
  5c5d52:	push   rbp
  5c5d53:	mov    rbp,rsp
  5c5d56:	push   r13
  5c5d58:	push   r12
  5c5d5a:	push   rbx
  5c5d5b:	sub    rsp,0x788
  5c5d62:	mov    QWORD PTR [rbp-0x708],rdi
  5c5d69:	mov    DWORD PTR [rbp-0x70c],esi
  5c5d6f:	mov    QWORD PTR [rbp-0x718],rdx
  5c5d76:	mov    QWORD PTR [rbp-0x720],rcx
  5c5d7d:	mov    DWORD PTR [rbp-0x724],r8d
  5c5d84:	mov    DWORD PTR [rbp-0x728],r9d
  5c5d8b:	mov    eax,DWORD PTR [rbp+0x20]
  5c5d8e:	mov    BYTE PTR [rbp-0x72c],al
  5c5d94:	mov    DWORD PTR [rbp-0x34c],0x0
  5c5d9e:	mov    rax,QWORD PTR [rbp-0x708]
  5c5da5:	mov    rdi,rax
  5c5da8:	call   0x5ffb94
  5c5dad:	mov    QWORD PTR [rbp-0x340],rax
  5c5db4:	mov    rax,QWORD PTR [rbp-0x718]
  5c5dbb:	mov    rax,QWORD PTR [rax]
  5c5dbe:	add    rax,0x10
  5c5dc2:	mov    rax,QWORD PTR [rax]
  5c5dc5:	mov    rdx,QWORD PTR [rbp-0x718]
  5c5dcc:	mov    esi,0x0
  5c5dd1:	mov    rdi,rdx
  5c5dd4:	call   rax
  5c5dd6:	mov    DWORD PTR [rbp-0x334],eax
  5c5ddc:	mov    rax,QWORD PTR [rbp-0x718]
  5c5de3:	mov    rax,QWORD PTR [rax]
  5c5de6:	add    rax,0x10
  5c5dea:	mov    rax,QWORD PTR [rax]
  5c5ded:	mov    rdx,QWORD PTR [rbp-0x718]
  5c5df4:	mov    esi,0x6
  5c5df9:	mov    rdi,rdx
  5c5dfc:	call   rax
  5c5dfe:	mov    DWORD PTR [rbp-0x330],eax
  5c5e04:	mov    rax,QWORD PTR [rbp-0x720]
  5c5e0b:	mov    rdi,rax
  5c5e0e:	call   0x4d48bc
  5c5e13:	mov    DWORD PTR [rbp-0x32c],eax
  5c5e19:	mov    DWORD PTR [rbp-0x328],0x0
  5c5e23:	mov    DWORD PTR [rbp-0x324],0x0
  5c5e2d:	mov    DWORD PTR [rbp-0x320],0x0
  5c5e37:	mov    rax,QWORD PTR [rbp-0x718]
  5c5e3e:	mov    rax,QWORD PTR [rax]
  5c5e41:	add    rax,0x10
  5c5e45:	mov    rax,QWORD PTR [rax]
  5c5e48:	mov    rdx,QWORD PTR [rbp-0x718]
  5c5e4f:	mov    esi,0x3
  5c5e54:	mov    rdi,rdx
  5c5e57:	call   rax
  5c5e59:	mov    DWORD PTR [rbp-0x31c],eax
  5c5e5f:	mov    rax,QWORD PTR [rbp-0x720]
  5c5e66:	add    rax,0x1c0
  5c5e6c:	mov    esi,0x139
  5c5e71:	mov    rdi,rax
  5c5e74:	call   0x4d483a
  5c5e79:	test   eax,eax
  5c5e7b:	setg   al
  5c5e7e:	test   al,al
  5c5e80:	je     0x5c5ec1
  5c5e82:	call   0x44bee8
  5c5e87:	mov    ebx,eax
  5c5e89:	mov    rax,QWORD PTR [rbp-0x720]
  5c5e90:	add    rax,0x1c0
  5c5e96:	mov    esi,0x139
  5c5e9b:	mov    rdi,rax
  5c5e9e:	call   0x4d483a
  5c5ea3:	mov    DWORD PTR [rbp-0x754],eax
  5c5ea9:	mov    edx,ebx
  5c5eab:	mov    eax,edx
  5c5ead:	sar    edx,0x1f
  5c5eb0:	idiv   DWORD PTR [rbp-0x754]
  5c5eb6:	mov    eax,edx
  5c5eb8:	add    eax,0x1
  5c5ebb:	mov    DWORD PTR [rbp-0x31c],eax
  5c5ec1:	mov    DWORD PTR [rbp-0x318],0x1
  5c5ecb:	cmp    DWORD PTR [rbp-0x31c],0x7
  5c5ed2:	jne    0x5c5ef6
  5c5ed4:	mov    rax,QWORD PTR [rbp-0x720]
  5c5edb:	add    rax,0x1c0
  5c5ee1:	mov    esi,0x9c
  5c5ee6:	mov    rdi,rax
  5c5ee9:	call   0x4d483a
  5c5eee:	mov    DWORD PTR [rbp-0x31c],eax
  5c5ef4:	jmp    0x5c5f00
  5c5ef6:	mov    DWORD PTR [rbp-0x318],0x0
  5c5f00:	mov    rax,QWORD PTR [rbp-0x718]
  5c5f07:	mov    rax,QWORD PTR [rax]
  5c5f0a:	add    rax,0x10
  5c5f0e:	mov    rax,QWORD PTR [rax]
  5c5f11:	mov    rdx,QWORD PTR [rbp-0x718]
  5c5f18:	mov    esi,0x8
  5c5f1d:	mov    rdi,rdx
  5c5f20:	call   rax
  5c5f22:	mov    DWORD PTR [rbp-0x314],eax
  5c5f28:	mov    rax,QWORD PTR [rbp-0x718]
  5c5f2f:	mov    ecx,0x0
  5c5f34:	mov    edx,DWORD PTR [rbp+0x10]
  5c5f37:	mov    esi,0x0
  5c5f3c:	mov    rdi,rax
  5c5f3f:	call   0x5d6fac
  5c5f44:	mov    QWORD PTR [rbp-0x348],rax
  5c5f4b:	mov    rax,QWORD PTR [rbp-0x708]
  5c5f52:	mov    eax,DWORD PTR [rax+0x15c]
  5c5f58:	cmp    eax,0x5
  5c5f5b:	jne    0x5c5f64
  5c5f5d:	mov    ebx,0x14
  5c5f62:	jmp    0x5c5f69
  5c5f64:	mov    ebx,0x5
  5c5f69:	mov    rax,QWORD PTR [rbp-0x718]
  5c5f70:	mov    rax,QWORD PTR [rax]
  5c5f73:	add    rax,0x10
  5c5f77:	mov    rax,QWORD PTR [rax]
  5c5f7a:	mov    rdx,QWORD PTR [rbp-0x718]
  5c5f81:	mov    esi,0x0
  5c5f86:	mov    rdi,rdx
  5c5f89:	call   rax
  5c5f8b:	mov    rdx,QWORD PTR [rbp-0x708]
  5c5f92:	movzx  edx,WORD PTR [rdx+0xd6]
  5c5f99:	movsx  r9d,dx
  5c5f9d:	mov    r8d,DWORD PTR [rbp-0x728]
  5c5fa4:	mov    ecx,DWORD PTR [rbp-0x724]
  5c5faa:	mov    edx,DWORD PTR [rbp-0x70c]
  5c5fb0:	mov    rsi,QWORD PTR [rbp-0x348]
  5c5fb7:	mov    rdi,QWORD PTR [rbp-0x720]
  5c5fbe:	mov    DWORD PTR [rsp+0x18],0x0
  5c5fc6:	mov    DWORD PTR [rsp+0x10],ebx
  5c5fca:	mov    ebx,DWORD PTR [rbp+0x10]
  5c5fcd:	mov    DWORD PTR [rsp+0x8],ebx
  5c5fd1:	mov    DWORD PTR [rsp],eax
  5c5fd4:	call   0x5b5670
  5c5fd9:	mov    DWORD PTR [rbp-0x410],0x0
  5c5fe3:	mov    DWORD PTR [rbp-0x40c],0x0
  5c5fed:	mov    DWORD PTR [rbp-0x408],0x0
  5c5ff7:	mov    DWORD PTR [rbp-0x420],0x0
  5c6001:	mov    DWORD PTR [rbp-0x41c],0x0
  5c600b:	mov    DWORD PTR [rbp-0x418],0x0
  5c6015:	mov    DWORD PTR [rbp-0x310],0x0
  5c601f:	mov    DWORD PTR [rbp-0x304],0x0
  5c6029:	mov    DWORD PTR [rbp-0x300],0x0
  5c6033:	mov    DWORD PTR [rbp-0x2fc],0x0
  5c603d:	mov    DWORD PTR [rbp-0x2f8],0x0
  5c6047:	mov    DWORD PTR [rbp-0x2f4],0x0
  5c6051:	mov    DWORD PTR [rbp-0x2f0],0x0
  5c605b:	mov    DWORD PTR [rbp-0x2ec],0x0
  5c6065:	mov    DWORD PTR [rbp-0x2e8],0x0
  5c606f:	mov    DWORD PTR [rbp-0x2e4],0x0
  5c6079:	mov    DWORD PTR [rbp-0x2e0],0x0
  5c6083:	mov    DWORD PTR [rbp-0x430],0x2
  5c608d:	mov    DWORD PTR [rbp-0x42c],0xf
  5c6097:	mov    DWORD PTR [rbp-0x428],0x11
  5c60a1:	mov    DWORD PTR [rbp-0x440],0x1
  5c60ab:	mov    DWORD PTR [rbp-0x43c],0xe
  5c60b5:	mov    DWORD PTR [rbp-0x438],0x10
  5c60bf:	mov    DWORD PTR [rbp-0x2d0],0x0
  5c60c9:	jmp    0x5c60e7
  5c60cb:	mov    eax,DWORD PTR [rbp-0x2d0]
  5c60d1:	cdqe
  5c60d3:	mov    edx,DWORD PTR [rbp-0x2d0]
  5c60d9:	mov    DWORD PTR [rbp+rax*4-0x700],edx
  5c60e0:	add    DWORD PTR [rbp-0x2d0],0x1
  5c60e7:	mov    eax,DWORD PTR [rbp-0x2d0]
  5c60ed:	cmp    eax,DWORD PTR [rbp-0x70c]
  5c60f3:	setl   al
  5c60f6:	test   al,al
  5c60f8:	jne    0x5c60cb
  5c60fa:	mov    DWORD PTR [rbp-0x2cc],0x1
  5c6104:	jmp    0x5c61f0
  5c6109:	mov    DWORD PTR [rbp-0x2c8],0x0
  5c6113:	jmp    0x5c61c9
  5c6118:	mov    eax,DWORD PTR [rbp-0x2c8]
  5c611e:	cdqe
  5c6120:	mov    eax,DWORD PTR [rbp+rax*4-0x700]
  5c6127:	movsxd rdx,eax
  5c612a:	mov    rax,rdx
  5c612d:	shl    rax,0x3
  5c6131:	add    rax,rdx
  5c6134:	shl    rax,0x3
  5c6138:	add    rax,QWORD PTR [rbp-0x348]
  5c613f:	mov    ecx,DWORD PTR [rax+0x3c]
  5c6142:	mov    eax,DWORD PTR [rbp-0x2c8]
  5c6148:	add    eax,0x1
  5c614b:	cdqe
  5c614d:	mov    eax,DWORD PTR [rbp+rax*4-0x700]
  5c6154:	movsxd rdx,eax
  5c6157:	mov    rax,rdx
  5c615a:	shl    rax,0x3
  5c615e:	add    rax,rdx
  5c6161:	shl    rax,0x3
  5c6165:	add    rax,QWORD PTR [rbp-0x348]
  5c616c:	mov    eax,DWORD PTR [rax+0x3c]
  5c616f:	cmp    ecx,eax
  5c6171:	jle    0x5c61c2
  5c6173:	mov    eax,DWORD PTR [rbp-0x2c8]
  5c6179:	cdqe
  5c617b:	mov    eax,DWORD PTR [rbp+rax*4-0x700]
  5c6182:	mov    DWORD PTR [rbp-0x2c4],eax
  5c6188:	mov    ecx,DWORD PTR [rbp-0x2c8]
  5c618e:	mov    eax,DWORD PTR [rbp-0x2c8]
  5c6194:	add    eax,0x1
  5c6197:	cdqe
  5c6199:	mov    edx,DWORD PTR [rbp+rax*4-0x700]
  5c61a0:	movsxd rax,ecx
  5c61a3:	mov    DWORD PTR [rbp+rax*4-0x700],edx
  5c61aa:	mov    eax,DWORD PTR [rbp-0x2c8]
  5c61b0:	add    eax,0x1
  5c61b3:	cdqe
  5c61b5:	mov    edx,DWORD PTR [rbp-0x2c4]
  5c61bb:	mov    DWORD PTR [rbp+rax*4-0x700],edx
  5c61c2:	add    DWORD PTR [rbp-0x2c8],0x1
  5c61c9:	mov    eax,DWORD PTR [rbp-0x70c]
  5c61cf:	sub    eax,0x1
  5c61d2:	sub    eax,DWORD PTR [rbp-0x2cc]
  5c61d8:	cmp    eax,DWORD PTR [rbp-0x2c8]
  5c61de:	setge  al
  5c61e1:	test   al,al
  5c61e3:	jne    0x5c6118
  5c61e9:	add    DWORD PTR [rbp-0x2cc],0x1
  5c61f0:	mov    eax,DWORD PTR [rbp-0x70c]
  5c61f6:	sub    eax,0x1
  5c61f9:	cmp    eax,DWORD PTR [rbp-0x2cc]
  5c61ff:	setge  al
  5c6202:	test   al,al
  5c6204:	jne    0x5c6109
  5c620a:	mov    BYTE PTR [rbp-0x2d9],0x0
  5c6211:	mov    eax,DWORD PTR [rbp-0x70c]
  5c6217:	mov    DWORD PTR [rbp-0x2d8],eax
  5c621d:	mov    BYTE PTR [rbp-0x2d1],0x0
  5c6224:	mov    DWORD PTR [rbp-0x2c0],0x0
  5c622e:	jmp    0x5cc92c
  5c6233:	mov    eax,DWORD PTR [rbp-0x2c0]
  5c6239:	cdqe
  5c623b:	mov    eax,DWORD PTR [rbp+rax*4-0x700]
  5c6242:	movsxd rdx,eax
  5c6245:	mov    rax,rdx
  5c6248:	shl    rax,0x3
  5c624c:	add    rax,rdx
  5c624f:	shl    rax,0x3
  5c6253:	add    rax,QWORD PTR [rbp-0x348]
  5c625a:	mov    eax,DWORD PTR [rax+0x3c]
  5c625d:	test   eax,eax
  5c625f:	jne    0x5c62bd
  5c6261:	mov    eax,DWORD PTR [rbp-0x2c0]
  5c6267:	cdqe
  5c6269:	mov    eax,DWORD PTR [rbp+rax*4-0x700]
  5c6270:	movsxd rdx,eax
  5c6273:	mov    rax,rdx
  5c6276:	shl    rax,0x3
  5c627a:	add    rax,rdx
  5c627d:	shl    rax,0x3
  5c6281:	add    rax,QWORD PTR [rbp-0x348]
  5c6288:	mov    eax,DWORD PTR [rax+0x40]
  5c628b:	mov    edi,eax
  5c628d:	call   0x4d4a00
  5c6292:	test   eax,eax
  5c6294:	sete   al
  5c6297:	test   al,al
  5c6299:	je     0x5c62aa
  5c629b:	mov    DWORD PTR [rbp-0x2d8],0x0
  5c62a5:	jmp    0x5cc943
  5c62aa:	mov    BYTE PTR [rbp-0x2d9],0x1
  5c62b1:	sub    DWORD PTR [rbp-0x2d8],0x1
  5c62b8:	jmp    0x5cc925
  5c62bd:	movzx  eax,BYTE PTR [rbp-0x2d9]
  5c62c4:	xor    eax,0x1
  5c62c7:	test   al,al
  5c62c9:	je     0x5c6311
  5c62cb:	mov    eax,DWORD PTR [rbp-0x2c0]
  5c62d1:	cdqe
  5c62d3:	mov    eax,DWORD PTR [rbp+rax*4-0x700]
  5c62da:	movsxd rdx,eax
  5c62dd:	mov    rax,rdx
  5c62e0:	shl    rax,0x3
  5c62e4:	add    rax,rdx
  5c62e7:	shl    rax,0x3
  5c62eb:	add    rax,QWORD PTR [rbp-0x348]
  5c62f2:	mov    eax,DWORD PTR [rax+0x40]
  5c62f5:	mov    edi,eax
  5c62f7:	call   0x4d4a00
  5c62fc:	test   eax,eax
  5c62fe:	sete   al
  5c6301:	test   al,al
  5c6303:	je     0x5c6311
  5c6305:	sub    DWORD PTR [rbp-0x2d8],0x1
  5c630c:	jmp    0x5cc925
  5c6311:	mov    eax,DWORD PTR [rbp-0x2c0]
  5c6317:	cdqe
  5c6319:	mov    eax,DWORD PTR [rbp+rax*4-0x700]
  5c6320:	movsxd rdx,eax
  5c6323:	mov    rax,rdx
  5c6326:	shl    rax,0x3
  5c632a:	add    rax,rdx
  5c632d:	shl    rax,0x3
  5c6331:	add    rax,QWORD PTR [rbp-0x348]
  5c6338:	mov    eax,DWORD PTR [rax+0x3c]
  5c633b:	mov    DWORD PTR [rbp-0x30c],eax
  5c6341:	mov    eax,DWORD PTR [rbp-0x2c0]
  5c6347:	cdqe
  5c6349:	mov    eax,DWORD PTR [rbp+rax*4-0x700]
  5c6350:	movsxd rdx,eax
  5c6353:	mov    rax,rdx
  5c6356:	shl    rax,0x3
  5c635a:	add    rax,rdx
  5c635d:	shl    rax,0x3
  5c6361:	add    rax,QWORD PTR [rbp-0x348]
  5c6368:	mov    eax,DWORD PTR [rax+0x44]
  5c636b:	mov    DWORD PTR [rbp-0x308],eax
  5c6371:	mov    rax,QWORD PTR [rbp-0x708]
  5c6378:	add    rax,0x1c0
  5c637e:	mov    esi,0xc1
  5c6383:	mov    rdi,rax
  5c6386:	call   0x4d483a
  5c638b:	and    eax,0x400
  5c6390:	test   eax,eax
  5c6392:	je     0x5c63b2
  5c6394:	movzx  eax,BYTE PTR [rbp-0x2d1]
  5c639b:	xor    eax,0x1
  5c639e:	test   al,al
  5c63a0:	je     0x5c63b2
  5c63a2:	cmp    DWORD PTR [rbp-0x30c],0x1
  5c63a9:	je     0x5c63b2
  5c63ab:	mov    eax,0x1
  5c63b0:	jmp    0x5c63b7
  5c63b2:	mov    eax,0x0
  5c63b7:	test   al,al
  5c63b9:	je     0x5c63ca
  5c63bb:	mov    DWORD PTR [rbp-0x2d8],0x0
  5c63c5:	jmp    0x5cc943
  5c63ca:	mov    rax,QWORD PTR [rbp-0x708]
  5c63d1:	add    rax,0xaf0
  5c63d7:	mov    rdi,rax
  5c63da:	call   0x5d8194
  5c63df:	xor    eax,0x1
  5c63e2:	test   al,al
  5c63e4:	je     0x5c64c5
  5c63ea:	mov    rax,QWORD PTR [rbp-0x720]
  5c63f1:	mov    rdi,rax
  5c63f4:	call   0x4b9eca
  5c63f9:	mov    DWORD PTR [rbp-0x460],eax
  5c63ff:	mov    eax,DWORD PTR [rbp-0x334]
  5c6405:	mov    DWORD PTR [rbp-0x45c],eax
  5c640b:	mov    eax,DWORD PTR [rbp-0x2c0]
  5c6411:	cdqe
  5c6413:	mov    eax,DWORD PTR [rbp+rax*4-0x700]
  5c641a:	mov    DWORD PTR [rbp-0x458],eax
  5c6420:	mov    rax,QWORD PTR [rbp-0x708]
  5c6427:	lea    rdx,[rax+0xaf0]
  5c642e:	lea    rax,[rbp-0x460]
  5c6435:	mov    rsi,rax
  5c6438:	mov    rdi,rdx
  5c643b:	call   0x5d81ae
  5c6440:	mov    QWORD PTR [rbp-0x470],rax
  5c6447:	mov    rax,QWORD PTR [rbp-0x708]
  5c644e:	add    rax,0xaf0
  5c6454:	mov    rdi,rax
  5c6457:	call   0x5d81d4
  5c645c:	mov    QWORD PTR [rbp-0x400],rax
  5c6463:	lea    rdx,[rbp-0x400]
  5c646a:	lea    rax,[rbp-0x470]
  5c6471:	mov    rsi,rdx
  5c6474:	mov    rdi,rax
  5c6477:	call   0x5d81ee
  5c647c:	test   al,al
  5c647e:	je     0x5c64c5
  5c6480:	lea    rax,[rbp-0x470]
  5c6487:	mov    rdi,rax
  5c648a:	call   0x5d8210
  5c648f:	mov    ebx,DWORD PTR [rax+0xc]
  5c6492:	lea    rax,[rbp-0x470]
  5c6499:	mov    rdi,rax
  5c649c:	call   0x5d8210
  5c64a1:	mov    eax,DWORD PTR [rax+0x10]
  5c64a4:	imul   eax,ebx
  5c64a7:	add    DWORD PTR [rbp-0x308],eax
  5c64ad:	lea    rax,[rbp-0x470]
  5c64b4:	mov    rdi,rax
  5c64b7:	call   0x5d8210
  5c64bc:	mov    edx,DWORD PTR [rax+0x10]
  5c64bf:	add    edx,0x1
  5c64c2:	mov    DWORD PTR [rax+0x10],edx
  5c64c5:	mov    rax,QWORD PTR [rbp-0x708]
  5c64cc:	mov    eax,DWORD PTR [rax+0x15c]
  5c64d2:	cmp    eax,0x3
  5c64d5:	je     0x5c64e9
  5c64d7:	mov    rax,QWORD PTR [rbp-0x708]
  5c64de:	mov    eax,DWORD PTR [rax+0x15c]
  5c64e4:	cmp    eax,0xe
  5c64e7:	jne    0x5c652b
  5c64e9:	cmp    DWORD PTR [rbp-0x30c],0xa
  5c64f0:	je     0x5c652b
  5c64f2:	cmp    DWORD PTR [rbp-0x30c],0xb
  5c64f9:	je     0x5c652b
  5c64fb:	cmp    DWORD PTR [rbp-0x30c],0x9
  5c6502:	je     0x5c652b
  5c6504:	cmp    DWORD PTR [rbp-0x30c],0xc
  5c650b:	je     0x5c652b
  5c650d:	cmp    DWORD PTR [rbp-0x30c],0xd
  5c6514:	je     0x5c652b
  5c6516:	cmp    DWORD PTR [rbp-0x30c],0x1
  5c651d:	je     0x5c652b
  5c651f:	sub    DWORD PTR [rbp-0x2d8],0x1
  5c6526:	jmp    0x5cc925
  5c652b:	mov    rax,QWORD PTR [rbp+0x28]
  5c652f:	movzx  eax,BYTE PTR [rax]
  5c6532:	xor    eax,0x1
  5c6535:	test   al,al
  5c6537:	je     0x5c6634
  5c653d:	mov    rax,QWORD PTR [rbp-0x708]
  5c6544:	add    rax,0x1c0
  5c654a:	mov    esi,0x15f
  5c654f:	mov    rdi,rax
  5c6552:	call   0x4d483a
  5c6557:	test   eax,eax
  5c6559:	jle    0x5c65b3
  5c655b:	cmp    DWORD PTR [rbp-0x330],0x0
  5c6562:	js     0x5c65b3
  5c6564:	cmp    DWORD PTR [rbp-0x330],0x7
  5c656b:	jg     0x5c65b3
  5c656d:	cmp    DWORD PTR [rbp-0x330],0x3
  5c6574:	je     0x5c65b3
  5c6576:	cmp    DWORD PTR [rbp-0x330],0x7
  5c657d:	je     0x5c65b3
  5c657f:	cmp    DWORD PTR [rbp-0x30c],0xa
  5c6586:	je     0x5c65b3
  5c6588:	cmp    DWORD PTR [rbp-0x30c],0xb
  5c658f:	je     0x5c65b3
  5c6591:	cmp    DWORD PTR [rbp-0x30c],0x9
  5c6598:	je     0x5c65b3
  5c659a:	cmp    DWORD PTR [rbp-0x30c],0xc
  5c65a1:	je     0x5c65b3
  5c65a3:	cmp    DWORD PTR [rbp-0x30c],0xd
  5c65aa:	je     0x5c65b3
  5c65ac:	mov    eax,0x1
  5c65b1:	jmp    0x5c65b8
  5c65b3:	mov    eax,0x0
  5c65b8:	test   al,al
  5c65ba:	je     0x5c666d
  5c65c0:	mov    rax,QWORD PTR [rbp-0x708]
  5c65c7:	add    rax,0x1c0
  5c65cd:	mov    ecx,0x1
  5c65d2:	mov    edx,0xffffffff
  5c65d7:	mov    esi,0x15f
  5c65dc:	mov    rdi,rax
  5c65df:	call   0x60abe0
  5c65e4:	mov    rax,QWORD PTR [rbp-0x708]
  5c65eb:	add    rax,0x1c0
  5c65f1:	mov    esi,0x15f
  5c65f6:	mov    rdi,rax
  5c65f9:	call   0x4d483a
  5c65fe:	test   eax,eax
  5c6600:	setle  al
  5c6603:	test   al,al
  5c6605:	je     0x5c6621
  5c6607:	mov    rax,QWORD PTR [rbp-0x708]
  5c660e:	add    rax,0x1c0
  5c6614:	mov    esi,0x157
  5c6619:	mov    rdi,rax
  5c661c:	call   0x60e794
  5c6621:	mov    rax,QWORD PTR [rbp+0x28]
  5c6625:	mov    BYTE PTR [rax],0x1
  5c6628:	sub    DWORD PTR [rbp-0x2d8],0x1
  5c662f:	jmp    0x5cc925
  5c6634:	cmp    DWORD PTR [rbp-0x30c],0xa
  5c663b:	je     0x5c666d
  5c663d:	cmp    DWORD PTR [rbp-0x30c],0xb
  5c6644:	je     0x5c666d
  5c6646:	cmp    DWORD PTR [rbp-0x30c],0x9
  5c664d:	je     0x5c666d
  5c664f:	cmp    DWORD PTR [rbp-0x30c],0xc
  5c6656:	je     0x5c666d
  5c6658:	cmp    DWORD PTR [rbp-0x30c],0xd
  5c665f:	je     0x5c666d
  5c6661:	sub    DWORD PTR [rbp-0x2d8],0x1
  5c6668:	jmp    0x5cc925
  5c666d:	cmp    DWORD PTR [rbp-0x30c],0x25
  5c6674:	ja     0x5cc925
  5c667a:	mov    eax,DWORD PTR [rbp-0x30c]
  5c6680:	lea    rdx,[rax*4+0x0]
  5c6688:	lea    rax,[rip+0xdc1315]        # 0x13879a4
  5c668f:	mov    eax,DWORD PTR [rdx+rax*1]
  5c6692:	movsxd rdx,eax
  5c6695:	lea    rax,[rip+0xdc1308]        # 0x13879a4
  5c669c:	lea    rax,[rdx+rax*1]
  5c66a0:	jmp    rax
  5c66a2:	mov    BYTE PTR [rbp-0x2d1],0x1
  5c66a9:	jmp    0x5cc925
  5c66ae:	mov    eax,DWORD PTR [rbp-0x31c]
  5c66b4:	mov    edx,DWORD PTR [rbp-0x308]
  5c66ba:	mov    ebx,edx
  5c66bc:	mov    ecx,eax
  5c66be:	sar    ebx,cl
  5c66c0:	mov    eax,ebx
  5c66c2:	and    eax,0x1
  5c66c5:	test   al,al
  5c66c7:	je     0x5cc8d9
  5c66cd:	mov    rax,QWORD PTR [rbp-0x708]
  5c66d4:	add    rax,0x1c0
  5c66da:	mov    esi,0x2
  5c66df:	mov    rdi,rax
  5c66e2:	call   0x4d483a
  5c66e7:	mov    DWORD PTR [rbp-0x410],eax
  5c66ed:	jmp    0x5cc925
  5c66f2:	mov    rax,QWORD PTR [rbp-0x718]
  5c66f9:	mov    rax,QWORD PTR [rax]
  5c66fc:	add    rax,0x10
  5c6700:	mov    rax,QWORD PTR [rax]
  5c6703:	mov    rdx,QWORD PTR [rbp-0x718]
  5c670a:	mov    esi,0x1a
  5c670f:	mov    rdi,rdx
  5c6712:	call   rax
  5c6714:	and    eax,0x1
  5c6717:	test   al,al
  5c6719:	je     0x5c673c
  5c671b:	mov    rax,QWORD PTR [rbp-0x708]
  5c6722:	add    rax,0x1c0
  5c6728:	mov    esi,0xa5
  5c672d:	mov    rdi,rax
  5c6730:	call   0x4d483a
  5c6735:	and    eax,0x2
  5c6738:	test   eax,eax
  5c673a:	jne    0x5c6786
  5c673c:	mov    rax,QWORD PTR [rbp-0x718]
  5c6743:	mov    rax,QWORD PTR [rax]
  5c6746:	add    rax,0x10
  5c674a:	mov    rax,QWORD PTR [rax]
  5c674d:	mov    rdx,QWORD PTR [rbp-0x718]
  5c6754:	mov    esi,0x1a
  5c6759:	mov    rdi,rdx
  5c675c:	call   rax
  5c675e:	and    eax,0x2
  5c6761:	test   eax,eax
  5c6763:	je     0x5c678d
  5c6765:	mov    rax,QWORD PTR [rbp-0x708]
  5c676c:	add    rax,0x1c0
  5c6772:	mov    esi,0xa5
  5c6777:	mov    rdi,rax
  5c677a:	call   0x4d483a
  5c677f:	and    eax,0x1
  5c6782:	test   al,al
  5c6784:	je     0x5c678d
  5c6786:	mov    eax,0x1
  5c678b:	jmp    0x5c6792
  5c678d:	mov    eax,0x0
  5c6792:	test   al,al
  5c6794:	je     0x5cc8dc
  5c679a:	mov    eax,DWORD PTR [rbp-0x308]
  5c67a0:	add    DWORD PTR [rbp-0x324],eax
  5c67a6:	mov    WORD PTR [rbp-0x480],0x4d
  5c67af:	mov    rax,QWORD PTR [rbp-0x718]
  5c67b6:	mov    rax,QWORD PTR [rax]
  5c67b9:	add    rax,0x10
  5c67bd:	mov    rax,QWORD PTR [rax]
  5c67c0:	mov    rdx,QWORD PTR [rbp-0x718]
  5c67c7:	mov    esi,0x1a
  5c67cc:	mov    rdi,rdx
  5c67cf:	call   rax
  5c67d1:	and    eax,0x3
  5c67d4:	mov    DWORD PTR [rbp-0x47c],eax
  5c67da:	mov    rax,QWORD PTR [rbp-0x718]
  5c67e1:	mov    rax,QWORD PTR [rax]
  5c67e4:	add    rax,0x20
  5c67e8:	mov    rax,QWORD PTR [rax]
  5c67eb:	mov    rdx,QWORD PTR [rbp-0x708]
  5c67f2:	mov    rbx,QWORD PTR [rbp-0x718]
  5c67f9:	mov    rcx,rdx
  5c67fc:	mov    edx,DWORD PTR [rbp+0x10]
  5c67ff:	mov    esi,0x14
  5c6804:	mov    rdi,rbx
  5c6807:	call   rax
  5c6809:	mov    edx,eax
  5c680b:	mov    eax,edx
  5c680d:	shl    eax,0x3
  5c6810:	add    eax,edx
  5c6812:	add    eax,eax
  5c6814:	mov    DWORD PTR [rbp-0x2bc],eax
  5c681a:	mov    rax,QWORD PTR [rbp-0x718]
  5c6821:	mov    rax,QWORD PTR [rax]
  5c6824:	add    rax,0x10
  5c6828:	mov    rax,QWORD PTR [rax]
  5c682b:	mov    rdx,QWORD PTR [rbp-0x718]
  5c6832:	mov    esi,0x0
  5c6837:	mov    rdi,rdx
  5c683a:	call   rax
  5c683c:	mov    edx,eax
  5c683e:	mov    rax,QWORD PTR [rbp-0x708]
  5c6845:	mov    eax,DWORD PTR [rax+0xc]
  5c6848:	lea    rbx,[rbp-0x480]
  5c684f:	mov    DWORD PTR [rsp+0x30],0x0
  5c6857:	mov    DWORD PTR [rsp+0x28],0x0
  5c685f:	mov    DWORD PTR [rsp+0x20],0x0
  5c6867:	mov    DWORD PTR [rsp+0x18],0x0
  5c686f:	mov    DWORD PTR [rsp+0x10],0x0
  5c6877:	mov    DWORD PTR [rsp+0x8],0x1
  5c687f:	mov    ecx,DWORD PTR [rbp-0x2bc]
  5c6885:	mov    DWORD PTR [rsp],ecx
  5c6888:	mov    r9d,0x1
  5c688e:	mov    r8,rbx
  5c6891:	mov    ecx,DWORD PTR [rbp+0x10]
  5c6894:	mov    esi,eax
  5c6896:	mov    rax,QWORD PTR [rip+0x18c614b]        # 0x1e8c9e8
  5c689d:	lea    rdi,[rax+0x38]
  5c68a1:	call   0x70f3a4
  5c68a6:	jmp    0x5cc925
  5c68ab:	mov    eax,DWORD PTR [rbp-0x308]
  5c68b1:	mov    DWORD PTR [rbp-0x328],eax
  5c68b7:	jmp    0x5cc925
  5c68bc:	cmp    DWORD PTR [rbp-0x308],0x0
  5c68c3:	jle    0x5c68f1
  5c68c5:	mov    rax,QWORD PTR [rbp-0x708]
  5c68cc:	add    rax,0x1c0
  5c68d2:	mov    esi,0x9e
  5c68d7:	mov    rdi,rax
  5c68da:	call   0x4d483a
  5c68df:	imul   eax,DWORD PTR [rbp-0x308]
  5c68e6:	add    DWORD PTR [rbp-0x324],eax
  5c68ec:	jmp    0x5cc925
  5c68f1:	cmp    DWORD PTR [rbp-0x308],0x0
  5c68f8:	jns    0x5cc8df
  5c68fe:	mov    rax,QWORD PTR [rbp-0x708]
  5c6905:	add    rax,0x1c0
  5c690b:	mov    esi,0x9d
  5c6910:	mov    rdi,rax
  5c6913:	call   0x4d483a
  5c6918:	mov    edx,DWORD PTR [rbp-0x308]
  5c691e:	neg    edx
  5c6920:	imul   eax,edx
  5c6923:	add    DWORD PTR [rbp-0x324],eax
  5c6929:	jmp    0x5cc925
  5c692e:	mov    eax,DWORD PTR [rbp-0x308]
  5c6934:	mov    DWORD PTR [rbp-0x2e8],eax
  5c693a:	jmp    0x5cc925
  5c693f:	mov    eax,DWORD PTR [rbp-0x308]
  5c6945:	mov    DWORD PTR [rbp-0x2e4],eax
  5c694b:	jmp    0x5cc925
  5c6950:	mov    eax,DWORD PTR [rbp-0x2c0]
  5c6956:	cdqe
  5c6958:	mov    eax,DWORD PTR [rbp+rax*4-0x700]
  5c695f:	movsxd rdx,eax
  5c6962:	mov    rax,rdx
  5c6965:	shl    rax,0x3
  5c6969:	add    rax,rdx
  5c696c:	shl    rax,0x3
  5c6970:	add    rax,QWORD PTR [rbp-0x348]
  5c6977:	mov    eax,DWORD PTR [rax+0x40]
  5c697a:	mov    DWORD PTR [rbp-0x300],eax
  5c6980:	jmp    0x5cc925
  5c6985:	mov    eax,DWORD PTR [rbp-0x2c0]
  5c698b:	cdqe
  5c698d:	mov    eax,DWORD PTR [rbp+rax*4-0x700]
  5c6994:	movsxd rdx,eax
  5c6997:	mov    rax,rdx
  5c699a:	shl    rax,0x3
  5c699e:	add    rax,rdx
  5c69a1:	shl    rax,0x3
  5c69a5:	add    rax,QWORD PTR [rbp-0x348]
  5c69ac:	mov    eax,DWORD PTR [rax+0x40]
  5c69af:	mov    DWORD PTR [rbp-0x304],eax
  5c69b5:	mov    eax,DWORD PTR [rbp-0x308]
  5c69bb:	mov    DWORD PTR [rbp-0x2fc],eax
  5c69c1:	jmp    0x5cc925
  5c69c6:	mov    eax,DWORD PTR [rbp-0x308]
  5c69cc:	mov    DWORD PTR [rbp-0x2f0],eax
  5c69d2:	jmp    0x5cc925
  5c69d7:	mov    eax,DWORD PTR [rbp-0x324]
  5c69dd:	add    eax,0x64
  5c69e0:	sub    eax,DWORD PTR [rbp+0x18]
  5c69e3:	mov    ecx,eax
  5c69e5:	imul   ecx,DWORD PTR [rbp-0x308]
  5c69ec:	mov    edx,0x51eb851f
  5c69f1:	mov    eax,ecx
  5c69f3:	imul   edx
  5c69f5:	sar    edx,0x5
  5c69f8:	mov    eax,ecx
  5c69fa:	sar    eax,0x1f
  5c69fd:	mov    ecx,edx
  5c69ff:	sub    ecx,eax
  5c6a01:	mov    eax,ecx
  5c6a03:	sub    eax,DWORD PTR [rbp+0x30]
  5c6a06:	mov    DWORD PTR [rbp-0x2b8],eax
  5c6a0c:	mov    eax,DWORD PTR [rbp-0x2b8]
  5c6a12:	mov    DWORD PTR [rbp-0x2b4],eax
  5c6a18:	cmp    DWORD PTR [rbp-0x30c],0xe
  5c6a1f:	jne    0x5c6a2b
  5c6a21:	mov    DWORD PTR [rbp-0x30c],0xb
  5c6a2b:	cmp    DWORD PTR [rbp-0x30c],0xf
  5c6a32:	jne    0x5c6a3e
  5c6a34:	mov    DWORD PTR [rbp-0x30c],0xc
  5c6a3e:	mov    eax,DWORD PTR [rbp-0x30c]
  5c6a44:	sub    eax,0xa
  5c6a47:	mov    DWORD PTR [rbp-0x2b0],eax
  5c6a4d:	cmp    DWORD PTR [rbp-0x2b0],0x0
  5c6a54:	jns    0x5c6a60
  5c6a56:	mov    DWORD PTR [rbp-0x2b0],0x0
  5c6a60:	mov    eax,DWORD PTR [rbp-0x2b0]
  5c6a66:	cdqe
  5c6a68:	mov    eax,DWORD PTR [rbp+rax*4-0x430]
  5c6a6f:	mov    rdx,QWORD PTR [rbp-0x708]
  5c6a76:	add    rdx,0x1c0
  5c6a7d:	mov    esi,eax
  5c6a7f:	mov    rdi,rdx
  5c6a82:	call   0x4d483a
  5c6a87:	cmp    eax,DWORD PTR [rbp-0x2b4]
  5c6a8d:	setl   al
  5c6a90:	test   al,al
  5c6a92:	je     0x5c6ac1
  5c6a94:	mov    eax,DWORD PTR [rbp-0x2b0]
  5c6a9a:	cdqe
  5c6a9c:	mov    eax,DWORD PTR [rbp+rax*4-0x430]
  5c6aa3:	mov    rdx,QWORD PTR [rbp-0x708]
  5c6aaa:	add    rdx,0x1c0
  5c6ab1:	mov    esi,eax
  5c6ab3:	mov    rdi,rdx
  5c6ab6:	call   0x4d483a
  5c6abb:	mov    DWORD PTR [rbp-0x2b4],eax
  5c6ac1:	cmp    DWORD PTR [rbp-0x2b0],0x0
  5c6ac8:	jne    0x5c6add
  5c6aca:	mov    rax,QWORD PTR [rbp-0x708]
  5c6ad1:	mov    edx,DWORD PTR [rbp-0x308]
  5c6ad7:	mov    DWORD PTR [rax+0x1248],edx
  5c6add:	cmp    DWORD PTR [rbp-0x2b0],0x2
  5c6ae4:	jle    0x5c6af7
  5c6ae6:	lea    rdi,[rip+0xdc0e4b]        # 0x1387938
  5c6aed:	mov    eax,0x0
  5c6af2:	call   0x44ae68
  5c6af7:	mov    eax,DWORD PTR [rbp-0x2b0]
  5c6afd:	cdqe
  5c6aff:	mov    edx,DWORD PTR [rbp-0x2b4]
  5c6b05:	mov    DWORD PTR [rbp+rax*4-0x410],edx
  5c6b0c:	mov    eax,DWORD PTR [rbp-0x2b4]
  5c6b12:	add    DWORD PTR [rbp-0x320],eax
  5c6b18:	jmp    0x5cc925
  5c6b1d:	cmp    DWORD PTR [rbp-0x30c],0xc
  5c6b24:	jne    0x5c6b5b
  5c6b26:	mov    rax,QWORD PTR [rbp-0x708]
  5c6b2d:	mov    eax,DWORD PTR [rax+0x15c]
  5c6b33:	test   eax,eax
  5c6b35:	js     0x5cc8e2
  5c6b3b:	mov    rax,QWORD PTR [rbp-0x708]
  5c6b42:	mov    eax,DWORD PTR [rax+0x15c]
  5c6b48:	cmp    eax,0x4
  5c6b4b:	jg     0x5cc8e5
  5c6b51:	mov    DWORD PTR [rbp-0x30c],0xa
  5c6b5b:	cmp    DWORD PTR [rbp-0x30c],0xd
  5c6b62:	jne    0x5c6b84
  5c6b64:	mov    rax,QWORD PTR [rbp-0x708]
  5c6b6b:	mov    eax,DWORD PTR [rax+0x15c]
  5c6b71:	cmp    eax,0x5
  5c6b74:	jne    0x5cc8e8
  5c6b7a:	mov    DWORD PTR [rbp-0x30c],0xa
  5c6b84:	mov    rax,QWORD PTR [rbp-0x720]
  5c6b8b:	add    rax,0x1c0
  5c6b91:	mov    esi,0x68
  5c6b96:	mov    rdi,rax
  5c6b99:	call   0x4d483a
  5c6b9e:	mov    ebx,eax
  5c6ba0:	mov    rax,QWORD PTR [rbp-0x720]
  5c6ba7:	add    rax,0x1c0
  5c6bad:	mov    esi,0x101
  5c6bb2:	mov    rdi,rax
  5c6bb5:	call   0x4d483a
  5c6bba:	add    eax,0x64
  5c6bbd:	mov    ecx,ebx
  5c6bbf:	imul   ecx,eax
  5c6bc2:	mov    edx,0x51eb851f
  5c6bc7:	mov    eax,ecx
  5c6bc9:	imul   edx
  5c6bcb:	sar    edx,0x5
  5c6bce:	mov    eax,ecx
  5c6bd0:	sar    eax,0x1f
  5c6bd3:	mov    ecx,edx
  5c6bd5:	sub    ecx,eax
  5c6bd7:	mov    eax,ecx
  5c6bd9:	mov    DWORD PTR [rbp-0x484],eax
  5c6bdf:	mov    eax,DWORD PTR [rbp-0x484]
  5c6be5:	test   eax,eax
  5c6be7:	jle    0x5c6c68
  5c6be9:	mov    rax,QWORD PTR [rbp-0x708]
  5c6bf0:	mov    eax,DWORD PTR [rax+0x15c]
  5c6bf6:	cmp    eax,0x4
  5c6bf9:	je     0x5c6c68
  5c6bfb:	mov    rax,QWORD PTR [rbp-0x708]
  5c6c02:	mov    eax,DWORD PTR [rax+0x15c]
  5c6c08:	cmp    eax,0xe
  5c6c0b:	je     0x5c6c68
  5c6c0d:	mov    rax,QWORD PTR [rbp-0x718]
  5c6c14:	mov    rax,QWORD PTR [rax]
  5c6c17:	add    rax,0x10
  5c6c1b:	mov    rax,QWORD PTR [rax]
  5c6c1e:	mov    rdx,QWORD PTR [rbp-0x718]
  5c6c25:	mov    esi,0x4
  5c6c2a:	mov    rdi,rdx
  5c6c2d:	call   rax
  5c6c2f:	test   eax,eax
  5c6c31:	je     0x5c6c61
  5c6c33:	mov    rax,QWORD PTR [rbp-0x720]
  5c6c3a:	add    rax,0x1c0
  5c6c40:	mov    esi,0x118
  5c6c45:	mov    rdi,rax
  5c6c48:	call   0x4d483a
  5c6c4d:	mov    edi,eax
  5c6c4f:	call   0x4d4a00
  5c6c54:	test   eax,eax
  5c6c56:	je     0x5c6c68
  5c6c58:	cmp    DWORD PTR [rbp-0x30c],0xa
  5c6c5f:	jne    0x5c6c68
  5c6c61:	mov    eax,0x1
  5c6c66:	jmp    0x5c6c6d
  5c6c68:	mov    eax,0x0
  5c6c6d:	test   al,al
  5c6c6f:	je     0x5c6d77
  5c6c75:	mov    DWORD PTR [rbp-0x488],0xb4
  5c6c7f:	lea    rcx,[rbp-0x488]
  5c6c86:	lea    rdx,[rbp-0x484]
  5c6c8d:	mov    rax,QWORD PTR [rbp-0x708]
  5c6c94:	mov    DWORD PTR [rsp+0x8],0x0
  5c6c9c:	mov    QWORD PTR [rsp],0x0
  5c6ca4:	mov    r9d,0x0
  5c6caa:	mov    r8,rcx
  5c6cad:	mov    rcx,rdx
  5c6cb0:	mov    rdx,rax
  5c6cb3:	mov    esi,0xa0
  5c6cb8:	mov    rax,QWORD PTR [rip+0x18c5d29]        # 0x1e8c9e8
  5c6cbf:	lea    rdi,[rax+0x38]
  5c6cc3:	call   0x710f22
  5c6cc8:	test   eax,eax
  5c6cca:	setne  al
  5c6ccd:	test   al,al
  5c6ccf:	je     0x5c6d77
  5c6cd5:	mov    WORD PTR [rbp-0x490],0xa0
  5c6cde:	mov    eax,DWORD PTR [rbp-0x484]
  5c6ce4:	mov    DWORD PTR [rbp-0x48c],eax
  5c6cea:	mov    ebx,DWORD PTR [rbp-0x488]
  5c6cf0:	mov    rax,QWORD PTR [rbp-0x720]
  5c6cf7:	add    rax,0x1c0
  5c6cfd:	mov    esi,0xd5
  5c6d02:	mov    rdi,rax
  5c6d05:	call   0x60e6dc
  5c6d0a:	add    eax,0x10000
  5c6d0f:	mov    edx,eax
  5c6d11:	mov    rax,QWORD PTR [rbp-0x708]
  5c6d18:	mov    eax,DWORD PTR [rax+0xc]
  5c6d1b:	lea    rsi,[rbp-0x490]
  5c6d22:	mov    DWORD PTR [rsp+0x30],0x0
  5c6d2a:	mov    DWORD PTR [rsp+0x28],0x0
  5c6d32:	mov    ecx,DWORD PTR [rbp-0x32c]
  5c6d38:	mov    DWORD PTR [rsp+0x20],ecx
  5c6d3c:	mov    DWORD PTR [rsp+0x18],0x0
  5c6d44:	mov    DWORD PTR [rsp+0x10],0x1
  5c6d4c:	mov    DWORD PTR [rsp+0x8],0x1
  5c6d54:	mov    DWORD PTR [rsp],ebx
  5c6d57:	mov    r9d,0x1
  5c6d5d:	mov    r8,rsi
  5c6d60:	mov    ecx,0x1
  5c6d65:	mov    esi,eax
  5c6d67:	mov    rax,QWORD PTR [rip+0x18c5c7a]        # 0x1e8c9e8
  5c6d6e:	lea    rdi,[rax+0x38]
  5c6d72:	call   0x70f3a4
  5c6d77:	mov    rax,QWORD PTR [rbp-0x720]
  5c6d7e:	add    rax,0x1c0
  5c6d84:	mov    esi,0x11e
  5c6d89:	mov    rdi,rax
  5c6d8c:	call   0x4d483a
  5c6d91:	mov    edi,eax
  5c6d93:	call   0x4d4a00
  5c6d98:	test   eax,eax
  5c6d9a:	setne  al
  5c6d9d:	test   al,al
  5c6d9f:	je     0x5c6eb5
  5c6da5:	mov    DWORD PTR [rbp-0x494],0x12
  5c6daf:	mov    DWORD PTR [rbp-0x498],0x0
  5c6db9:	mov    rbx,QWORD PTR [rbp-0x720]
  5c6dc0:	lea    rcx,[rbp-0x494]
  5c6dc7:	lea    rdx,[rbp-0x498]
  5c6dce:	mov    rax,QWORD PTR [rbp-0x708]
  5c6dd5:	mov    DWORD PTR [rsp+0x8],0x0
  5c6ddd:	mov    QWORD PTR [rsp],0x0
  5c6de5:	mov    r9,rbx
  5c6de8:	mov    r8,rcx
  5c6deb:	mov    rcx,rdx
  5c6dee:	mov    rdx,rax
  5c6df1:	mov    esi,0x65
  5c6df6:	mov    rax,QWORD PTR [rip+0x18c5beb]        # 0x1e8c9e8
  5c6dfd:	lea    rdi,[rax+0x38]
  5c6e01:	call   0x710f22
  5c6e06:	test   eax,eax
  5c6e08:	setne  al
  5c6e0b:	test   al,al
  5c6e0d:	je     0x5c6eb5
  5c6e13:	mov    WORD PTR [rbp-0x4a0],0x65
  5c6e1c:	mov    eax,DWORD PTR [rbp-0x498]
  5c6e22:	mov    DWORD PTR [rbp-0x49c],eax
  5c6e28:	mov    ebx,DWORD PTR [rbp-0x494]
  5c6e2e:	mov    rax,QWORD PTR [rbp-0x720]
  5c6e35:	add    rax,0x1c0
  5c6e3b:	mov    esi,0x11c
  5c6e40:	mov    rdi,rax
  5c6e43:	call   0x60e6dc
  5c6e48:	add    eax,0x10000
  5c6e4d:	mov    edx,eax
  5c6e4f:	mov    rax,QWORD PTR [rbp-0x708]
  5c6e56:	mov    eax,DWORD PTR [rax+0xc]
  5c6e59:	lea    rsi,[rbp-0x4a0]
  5c6e60:	mov    DWORD PTR [rsp+0x30],0x0
  5c6e68:	mov    DWORD PTR [rsp+0x28],0x0
  5c6e70:	mov    ecx,DWORD PTR [rbp-0x32c]
  5c6e76:	mov    DWORD PTR [rsp+0x20],ecx
  5c6e7a:	mov    DWORD PTR [rsp+0x18],0x0
  5c6e82:	mov    DWORD PTR [rsp+0x10],0x1
  5c6e8a:	mov    DWORD PTR [rsp+0x8],0x1
  5c6e92:	mov    DWORD PTR [rsp],ebx
  5c6e95:	mov    r9d,0x1
  5c6e9b:	mov    r8,rsi
  5c6e9e:	mov    ecx,0x1
  5c6ea3:	mov    esi,eax
  5c6ea5:	mov    rax,QWORD PTR [rip+0x18c5b3c]        # 0x1e8c9e8
  5c6eac:	lea    rdi,[rax+0x38]
  5c6eb0:	call   0x70f3a4
  5c6eb5:	mov    rax,QWORD PTR [rbp-0x720]
  5c6ebc:	add    rax,0x1c0
  5c6ec2:	mov    esi,0x11f
  5c6ec7:	mov    rdi,rax
  5c6eca:	call   0x4d483a
  5c6ecf:	mov    edi,eax
  5c6ed1:	call   0x4d4a00
  5c6ed6:	test   eax,eax
  5c6ed8:	setne  al
  5c6edb:	test   al,al
  5c6edd:	je     0x5c6ff3
  5c6ee3:	mov    DWORD PTR [rbp-0x4a4],0x12
  5c6eed:	mov    DWORD PTR [rbp-0x4a8],0x0
  5c6ef7:	mov    rbx,QWORD PTR [rbp-0x720]
  5c6efe:	lea    rcx,[rbp-0x4a4]
  5c6f05:	lea    rdx,[rbp-0x4a8]
  5c6f0c:	mov    rax,QWORD PTR [rbp-0x708]
  5c6f13:	mov    DWORD PTR [rsp+0x8],0x0
  5c6f1b:	mov    QWORD PTR [rsp],0x0
  5c6f23:	mov    r9,rbx
  5c6f26:	mov    r8,rcx
  5c6f29:	mov    rcx,rdx
  5c6f2c:	mov    rdx,rax
  5c6f2f:	mov    esi,0x68
  5c6f34:	mov    rax,QWORD PTR [rip+0x18c5aad]        # 0x1e8c9e8
  5c6f3b:	lea    rdi,[rax+0x38]
  5c6f3f:	call   0x710f22
  5c6f44:	test   eax,eax
  5c6f46:	setne  al
  5c6f49:	test   al,al
  5c6f4b:	je     0x5c6ff3
  5c6f51:	mov    WORD PTR [rbp-0x4b0],0x68
  5c6f5a:	mov    eax,DWORD PTR [rbp-0x4a8]
  5c6f60:	mov    DWORD PTR [rbp-0x4ac],eax
  5c6f66:	mov    ebx,DWORD PTR [rbp-0x4a4]
  5c6f6c:	mov    rax,QWORD PTR [rbp-0x720]
  5c6f73:	add    rax,0x1c0
  5c6f79:	mov    esi,0x11d
  5c6f7e:	mov    rdi,rax
  5c6f81:	call   0x60e6dc
  5c6f86:	add    eax,0x10000
  5c6f8b:	mov    edx,eax
  5c6f8d:	mov    rax,QWORD PTR [rbp-0x708]
  5c6f94:	mov    eax,DWORD PTR [rax+0xc]
  5c6f97:	lea    rsi,[rbp-0x4b0]
  5c6f9e:	mov    DWORD PTR [rsp+0x30],0x0
  5c6fa6:	mov    DWORD PTR [rsp+0x28],0x0
  5c6fae:	mov    ecx,DWORD PTR [rbp-0x32c]
  5c6fb4:	mov    DWORD PTR [rsp+0x20],ecx
  5c6fb8:	mov    DWORD PTR [rsp+0x18],0x0
  5c6fc0:	mov    DWORD PTR [rsp+0x10],0x1
  5c6fc8:	mov    DWORD PTR [rsp+0x8],0x1
  5c6fd0:	mov    DWORD PTR [rsp],ebx
  5c6fd3:	mov    r9d,0x1
  5c6fd9:	mov    r8,rsi
  5c6fdc:	mov    ecx,0x1
  5c6fe1:	mov    esi,eax
  5c6fe3:	mov    rax,QWORD PTR [rip+0x18c59fe]        # 0x1e8c9e8
  5c6fea:	lea    rdi,[rax+0x38]
  5c6fee:	call   0x70f3a4
  5c6ff3:	mov    rax,QWORD PTR [rbp-0x708]
  5c6ffa:	add    rax,0x1c0
  5c7000:	mov    esi,0x17b
  5c7005:	mov    rdi,rax
  5c7008:	call   0x4d483a
  5c700d:	test   eax,eax
  5c700f:	setg   al
  5c7012:	test   al,al
  5c7014:	je     0x5c713e
  5c701a:	mov    rax,QWORD PTR [rbp-0x708]
  5c7021:	add    rax,0x1c0
  5c7027:	mov    esi,0x17b
  5c702c:	mov    rdi,rax
  5c702f:	call   0x4d483a
  5c7034:	mov    DWORD PTR [rbp-0x4b4],eax
  5c703a:	mov    DWORD PTR [rbp-0x4b8],0x0
  5c7044:	mov    rbx,QWORD PTR [rbp-0x720]
  5c704b:	lea    rcx,[rbp-0x4b4]
  5c7052:	lea    rdx,[rbp-0x4b8]
  5c7059:	mov    rax,QWORD PTR [rbp-0x708]
  5c7060:	mov    DWORD PTR [rsp+0x8],0x0
  5c7068:	mov    QWORD PTR [rsp],0x0
  5c7070:	mov    r9,rbx
  5c7073:	mov    r8,rcx
  5c7076:	mov    rcx,rdx
  5c7079:	mov    rdx,rax
  5c707c:	mov    esi,0x68
  5c7081:	mov    rax,QWORD PTR [rip+0x18c5960]        # 0x1e8c9e8
  5c7088:	lea    rdi,[rax+0x38]
  5c708c:	call   0x710f22
  5c7091:	test   eax,eax
  5c7093:	setne  al
  5c7096:	test   al,al
  5c7098:	je     0x5c713e
  5c709e:	mov    WORD PTR [rbp-0x4c0],0x68
  5c70a7:	mov    eax,DWORD PTR [rbp-0x4b8]
  5c70ad:	mov    DWORD PTR [rbp-0x4bc],eax
  5c70b3:	mov    ebx,DWORD PTR [rbp-0x4b4]
  5c70b9:	mov    rax,QWORD PTR [rbp-0x708]
  5c70c0:	add    rax,0x1c0
  5c70c6:	mov    esi,0x17f
  5c70cb:	mov    rdi,rax
  5c70ce:	call   0x60e6dc
  5c70d3:	add    eax,0x10000
  5c70d8:	mov    edx,eax
  5c70da:	mov    rax,QWORD PTR [rbp-0x708]
  5c70e1:	mov    eax,DWORD PTR [rax+0xc]
  5c70e4:	lea    rcx,[rbp-0x4c0]
  5c70eb:	mov    DWORD PTR [rsp+0x30],0x0
  5c70f3:	mov    DWORD PTR [rsp+0x28],0x0
  5c70fb:	mov    DWORD PTR [rsp+0x20],0x0
  5c7103:	mov    DWORD PTR [rsp+0x18],0x0
  5c710b:	mov    DWORD PTR [rsp+0x10],0x1
  5c7113:	mov    DWORD PTR [rsp+0x8],0x1
  5c711b:	mov    DWORD PTR [rsp],ebx
  5c711e:	mov    r9d,0x1
  5c7124:	mov    r8,rcx
  5c7127:	mov    ecx,0x1
  5c712c:	mov    esi,eax
  5c712e:	mov    rax,QWORD PTR [rip+0x18c58b3]        # 0x1e8c9e8
  5c7135:	lea    rdi,[rax+0x38]
  5c7139:	call   0x70f3a4
  5c713e:	mov    rax,QWORD PTR [rbp-0x720]
  5c7145:	add    rax,0x1c0
  5c714b:	mov    esi,0x120
  5c7150:	mov    rdi,rax
  5c7153:	call   0x4d483a
  5c7158:	mov    edi,eax
  5c715a:	call   0x4d4a00
  5c715f:	test   eax,eax
  5c7161:	setne  al
  5c7164:	test   al,al
  5c7166:	je     0x5c727c
  5c716c:	mov    DWORD PTR [rbp-0x4c4],0x12
  5c7176:	mov    DWORD PTR [rbp-0x4c8],0x0
  5c7180:	mov    rbx,QWORD PTR [rbp-0x720]
  5c7187:	lea    rcx,[rbp-0x4c4]
  5c718e:	lea    rdx,[rbp-0x4c8]
  5c7195:	mov    rax,QWORD PTR [rbp-0x708]
  5c719c:	mov    DWORD PTR [rsp+0x8],0x0
  5c71a4:	mov    QWORD PTR [rsp],0x0
  5c71ac:	mov    r9,rbx
  5c71af:	mov    r8,rcx
  5c71b2:	mov    rcx,rdx
  5c71b5:	mov    rdx,rax
  5c71b8:	mov    esi,0x67
  5c71bd:	mov    rax,QWORD PTR [rip+0x18c5824]        # 0x1e8c9e8
  5c71c4:	lea    rdi,[rax+0x38]
  5c71c8:	call   0x710f22
  5c71cd:	test   eax,eax
  5c71cf:	setne  al
  5c71d2:	test   al,al
  5c71d4:	je     0x5c727c
  5c71da:	mov    WORD PTR [rbp-0x4d0],0x67
  5c71e3:	mov    eax,DWORD PTR [rbp-0x4c8]
  5c71e9:	mov    DWORD PTR [rbp-0x4cc],eax
  5c71ef:	mov    ebx,DWORD PTR [rbp-0x4c4]
  5c71f5:	mov    rax,QWORD PTR [rbp-0x720]
  5c71fc:	add    rax,0x1c0
  5c7202:	mov    esi,0x11e
  5c7207:	mov    rdi,rax
  5c720a:	call   0x60e6dc
  5c720f:	add    eax,0x10000
  5c7214:	mov    edx,eax
  5c7216:	mov    rax,QWORD PTR [rbp-0x708]
  5c721d:	mov    eax,DWORD PTR [rax+0xc]
  5c7220:	lea    rsi,[rbp-0x4d0]
  5c7227:	mov    DWORD PTR [rsp+0x30],0x0
  5c722f:	mov    DWORD PTR [rsp+0x28],0x0
  5c7237:	mov    ecx,DWORD PTR [rbp-0x32c]
  5c723d:	mov    DWORD PTR [rsp+0x20],ecx
  5c7241:	mov    DWORD PTR [rsp+0x18],0x0
  5c7249:	mov    DWORD PTR [rsp+0x10],0x1
  5c7251:	mov    DWORD PTR [rsp+0x8],0x1
  5c7259:	mov    DWORD PTR [rsp],ebx
  5c725c:	mov    r9d,0x1
  5c7262:	mov    r8,rsi
  5c7265:	mov    ecx,0x1
  5c726a:	mov    esi,eax
  5c726c:	mov    rax,QWORD PTR [rip+0x18c5775]        # 0x1e8c9e8
  5c7273:	lea    rdi,[rax+0x38]
  5c7277:	call   0x70f3a4
  5c727c:	mov    rax,QWORD PTR [rbp-0x720]
  5c7283:	add    rax,0x1c0
  5c7289:	mov    esi,0x121
  5c728e:	mov    rdi,rax
  5c7291:	call   0x4d483a
  5c7296:	mov    edi,eax
  5c7298:	call   0x4d4a00
  5c729d:	test   eax,eax
  5c729f:	setne  al
  5c72a2:	test   al,al
  5c72a4:	je     0x5c73ba
  5c72aa:	mov    DWORD PTR [rbp-0x4d4],0x12
  5c72b4:	mov    DWORD PTR [rbp-0x4d8],0x0
  5c72be:	mov    rbx,QWORD PTR [rbp-0x720]
  5c72c5:	lea    rcx,[rbp-0x4d4]
  5c72cc:	lea    rdx,[rbp-0x4d8]
  5c72d3:	mov    rax,QWORD PTR [rbp-0x708]
  5c72da:	mov    DWORD PTR [rsp+0x8],0x0
  5c72e2:	mov    QWORD PTR [rsp],0x0
  5c72ea:	mov    r9,rbx
  5c72ed:	mov    r8,rcx
  5c72f0:	mov    rcx,rdx
  5c72f3:	mov    rdx,rax
  5c72f6:	mov    esi,0x66
  5c72fb:	mov    rax,QWORD PTR [rip+0x18c56e6]        # 0x1e8c9e8
  5c7302:	lea    rdi,[rax+0x38]
  5c7306:	call   0x710f22
  5c730b:	test   eax,eax
  5c730d:	setne  al
  5c7310:	test   al,al
  5c7312:	je     0x5c73ba
  5c7318:	mov    WORD PTR [rbp-0x4e0],0x66
  5c7321:	mov    eax,DWORD PTR [rbp-0x4d8]
  5c7327:	mov    DWORD PTR [rbp-0x4dc],eax
  5c732d:	mov    ebx,DWORD PTR [rbp-0x4d4]
  5c7333:	mov    rax,QWORD PTR [rbp-0x720]
  5c733a:	add    rax,0x1c0
  5c7340:	mov    esi,0x11f
  5c7345:	mov    rdi,rax
  5c7348:	call   0x60e6dc
  5c734d:	add    eax,0x10000
  5c7352:	mov    edx,eax
  5c7354:	mov    rax,QWORD PTR [rbp-0x708]
  5c735b:	mov    eax,DWORD PTR [rax+0xc]
  5c735e:	lea    rsi,[rbp-0x4e0]
  5c7365:	mov    DWORD PTR [rsp+0x30],0x0
  5c736d:	mov    DWORD PTR [rsp+0x28],0x0
  5c7375:	mov    ecx,DWORD PTR [rbp-0x32c]
  5c737b:	mov    DWORD PTR [rsp+0x20],ecx
  5c737f:	mov    DWORD PTR [rsp+0x18],0x0
  5c7387:	mov    DWORD PTR [rsp+0x10],0x1
  5c738f:	mov    DWORD PTR [rsp+0x8],0x1
  5c7397:	mov    DWORD PTR [rsp],ebx
  5c739a:	mov    r9d,0x1
  5c73a0:	mov    r8,rsi
  5c73a3:	mov    ecx,0x1
  5c73a8:	mov    esi,eax
  5c73aa:	mov    rax,QWORD PTR [rip+0x18c5637]        # 0x1e8c9e8
  5c73b1:	lea    rdi,[rax+0x38]
  5c73b5:	call   0x70f3a4
  5c73ba:	mov    rax,QWORD PTR [rbp-0x720]
  5c73c1:	add    rax,0x1c0
  5c73c7:	mov    esi,0x122
  5c73cc:	mov    rdi,rax
  5c73cf:	call   0x4d483a
  5c73d4:	mov    edi,eax
  5c73d6:	call   0x4d4a00
  5c73db:	test   eax,eax
  5c73dd:	setne  al
  5c73e0:	test   al,al
  5c73e2:	je     0x5c73ee
  5c73e4:	mov    DWORD PTR [rbp-0x2e0],0x1
  5c73ee:	mov    rax,QWORD PTR [rbp-0x720]
  5c73f5:	add    rax,0x1c0
  5c73fb:	mov    esi,0x123
  5c7400:	mov    rdi,rax
  5c7403:	call   0x4d483a
  5c7408:	mov    edi,eax
  5c740a:	call   0x4d4a00
  5c740f:	test   eax,eax
  5c7411:	setne  al
  5c7414:	test   al,al
  5c7416:	je     0x5c7651
  5c741c:	mov    DWORD PTR [rbp-0x4e4],0x24
  5c7426:	mov    DWORD PTR [rbp-0x4e8],0x1e
  5c7430:	mov    rbx,QWORD PTR [rbp-0x720]
  5c7437:	lea    rcx,[rbp-0x4e4]
  5c743e:	lea    rdx,[rbp-0x4e8]
  5c7445:	mov    rax,QWORD PTR [rbp-0x708]
  5c744c:	mov    DWORD PTR [rsp+0x8],0x0
  5c7454:	mov    QWORD PTR [rsp],0x0
  5c745c:	mov    r9,rbx
  5c745f:	mov    r8,rcx
  5c7462:	mov    rcx,rdx
  5c7465:	mov    rdx,rax
  5c7468:	mov    esi,0xea
  5c746d:	mov    rax,QWORD PTR [rip+0x18c5574]        # 0x1e8c9e8
  5c7474:	lea    rdi,[rax+0x38]
  5c7478:	call   0x710f22
  5c747d:	test   eax,eax
  5c747f:	setne  al
  5c7482:	test   al,al
  5c7484:	je     0x5c7541
  5c748a:	mov    WORD PTR [rbp-0x500],0xea
  5c7493:	mov    eax,DWORD PTR [rbp-0x4e8]
  5c7499:	mov    DWORD PTR [rbp-0x4fc],eax
  5c749f:	mov    WORD PTR [rbp-0x4f8],0x4b
  5c74a8:	mov    eax,DWORD PTR [rbp-0x4e8]
  5c74ae:	mov    DWORD PTR [rbp-0x4f4],eax
  5c74b4:	mov    ebx,DWORD PTR [rbp-0x4e4]
  5c74ba:	mov    rax,QWORD PTR [rbp-0x720]
  5c74c1:	add    rax,0x1c0
  5c74c7:	mov    esi,0x121
  5c74cc:	mov    rdi,rax
  5c74cf:	call   0x60e6dc
  5c74d4:	add    eax,0x10000
  5c74d9:	mov    edx,eax
  5c74db:	mov    rax,QWORD PTR [rbp-0x708]
  5c74e2:	mov    eax,DWORD PTR [rax+0xc]
  5c74e5:	lea    rsi,[rbp-0x500]
  5c74ec:	mov    DWORD PTR [rsp+0x30],0x0
  5c74f4:	mov    DWORD PTR [rsp+0x28],0x0
  5c74fc:	mov    ecx,DWORD PTR [rbp-0x32c]
  5c7502:	mov    DWORD PTR [rsp+0x20],ecx
  5c7506:	mov    DWORD PTR [rsp+0x18],0x0
  5c750e:	mov    DWORD PTR [rsp+0x10],0x1
  5c7516:	mov    DWORD PTR [rsp+0x8],0x1
  5c751e:	mov    DWORD PTR [rsp],ebx
  5c7521:	mov    r9d,0x2
  5c7527:	mov    r8,rsi
  5c752a:	mov    ecx,0x1
  5c752f:	mov    esi,eax
  5c7531:	mov    rax,QWORD PTR [rip+0x18c54b0]        # 0x1e8c9e8
  5c7538:	lea    rdi,[rax+0x38]
  5c753c:	call   0x70f3a4
  5c7541:	mov    DWORD PTR [rbp-0x4e4],0x24
  5c754b:	mov    DWORD PTR [rbp-0x4e8],0x1e
  5c7555:	mov    rbx,QWORD PTR [rbp-0x720]
  5c755c:	lea    rcx,[rbp-0x4e4]
  5c7563:	lea    rdx,[rbp-0x4e8]
  5c756a:	mov    rax,QWORD PTR [rbp-0x708]
  5c7571:	mov    DWORD PTR [rsp+0x8],0x0
  5c7579:	mov    QWORD PTR [rsp],0x0
  5c7581:	mov    r9,rbx
  5c7584:	mov    r8,rcx
  5c7587:	mov    rcx,rdx
  5c758a:	mov    rdx,rax
  5c758d:	mov    esi,0x4b
  5c7592:	mov    rax,QWORD PTR [rip+0x18c544f]        # 0x1e8c9e8
  5c7599:	lea    rdi,[rax+0x38]
  5c759d:	call   0x710f22
  5c75a2:	test   eax,eax
  5c75a4:	setne  al
  5c75a7:	test   al,al
  5c75a9:	je     0x5c7651
  5c75af:	mov    WORD PTR [rbp-0x510],0x4b
  5c75b8:	mov    eax,DWORD PTR [rbp-0x4e8]
  5c75be:	mov    DWORD PTR [rbp-0x50c],eax
  5c75c4:	mov    ebx,DWORD PTR [rbp-0x4e4]
  5c75ca:	mov    rax,QWORD PTR [rbp-0x720]
  5c75d1:	add    rax,0x1c0
  5c75d7:	mov    esi,0x121
  5c75dc:	mov    rdi,rax
  5c75df:	call   0x60e6dc
  5c75e4:	add    eax,0x10000
  5c75e9:	mov    edx,eax
  5c75eb:	mov    rax,QWORD PTR [rbp-0x708]
  5c75f2:	mov    eax,DWORD PTR [rax+0xc]
  5c75f5:	lea    rsi,[rbp-0x510]
  5c75fc:	mov    DWORD PTR [rsp+0x30],0x0
  5c7604:	mov    DWORD PTR [rsp+0x28],0x0
  5c760c:	mov    ecx,DWORD PTR [rbp-0x32c]
  5c7612:	mov    DWORD PTR [rsp+0x20],ecx
  5c7616:	mov    DWORD PTR [rsp+0x18],0x0
  5c761e:	mov    DWORD PTR [rsp+0x10],0x1
  5c7626:	mov    DWORD PTR [rsp+0x8],0x1
  5c762e:	mov    DWORD PTR [rsp],ebx
  5c7631:	mov    r9d,0x1
  5c7637:	mov    r8,rsi
  5c763a:	mov    ecx,0x1
  5c763f:	mov    esi,eax
  5c7641:	mov    rax,QWORD PTR [rip+0x18c53a0]        # 0x1e8c9e8
  5c7648:	lea    rdi,[rax+0x38]
  5c764c:	call   0x70f3a4
  5c7651:	mov    rax,QWORD PTR [rbp-0x720]
  5c7658:	add    rax,0x1c0
  5c765e:	mov    esi,0x124
  5c7663:	mov    rdi,rax
  5c7666:	call   0x4d483a
  5c766b:	mov    edi,eax
  5c766d:	call   0x4d4a00
  5c7672:	test   eax,eax
  5c7674:	setne  al
  5c7677:	test   al,al
  5c7679:	je     0x5c778f
  5c767f:	mov    DWORD PTR [rbp-0x514],0x24
  5c7689:	mov    DWORD PTR [rbp-0x518],0x1e
  5c7693:	mov    rbx,QWORD PTR [rbp-0x720]
  5c769a:	lea    rcx,[rbp-0x514]
  5c76a1:	lea    rdx,[rbp-0x518]
  5c76a8:	mov    rax,QWORD PTR [rbp-0x708]
  5c76af:	mov    DWORD PTR [rsp+0x8],0x0
  5c76b7:	mov    QWORD PTR [rsp],0x0
  5c76bf:	mov    r9,rbx
  5c76c2:	mov    r8,rcx
  5c76c5:	mov    rcx,rdx
  5c76c8:	mov    rdx,rax
  5c76cb:	mov    esi,0x44
  5c76d0:	mov    rax,QWORD PTR [rip+0x18c5311]        # 0x1e8c9e8
  5c76d7:	lea    rdi,[rax+0x38]
  5c76db:	call   0x710f22
  5c76e0:	test   eax,eax
  5c76e2:	setne  al
  5c76e5:	test   al,al
  5c76e7:	je     0x5c778f
  5c76ed:	mov    WORD PTR [rbp-0x520],0x44
  5c76f6:	mov    eax,DWORD PTR [rbp-0x518]
  5c76fc:	mov    DWORD PTR [rbp-0x51c],eax
  5c7702:	mov    ebx,DWORD PTR [rbp-0x514]
  5c7708:	mov    rax,QWORD PTR [rbp-0x720]
  5c770f:	add    rax,0x1c0
  5c7715:	mov    esi,0x122
  5c771a:	mov    rdi,rax
  5c771d:	call   0x60e6dc
  5c7722:	add    eax,0x10000
  5c7727:	mov    edx,eax
  5c7729:	mov    rax,QWORD PTR [rbp-0x708]
  5c7730:	mov    eax,DWORD PTR [rax+0xc]
  5c7733:	lea    rsi,[rbp-0x520]
  5c773a:	mov    DWORD PTR [rsp+0x30],0x0
  5c7742:	mov    DWORD PTR [rsp+0x28],0x0
  5c774a:	mov    ecx,DWORD PTR [rbp-0x32c]
  5c7750:	mov    DWORD PTR [rsp+0x20],ecx
  5c7754:	mov    DWORD PTR [rsp+0x18],0x0
  5c775c:	mov    DWORD PTR [rsp+0x10],0x1
  5c7764:	mov    DWORD PTR [rsp+0x8],0x1
  5c776c:	mov    DWORD PTR [rsp],ebx
  5c776f:	mov    r9d,0x1
  5c7775:	mov    r8,rsi
  5c7778:	mov    ecx,0x1
  5c777d:	mov    esi,eax
  5c777f:	mov    rax,QWORD PTR [rip+0x18c5262]        # 0x1e8c9e8
  5c7786:	lea    rdi,[rax+0x38]
  5c778a:	call   0x70f3a4
  5c778f:	mov    rax,QWORD PTR [rbp-0x720]
  5c7796:	add    rax,0x1c0
  5c779c:	mov    esi,0x125
  5c77a1:	mov    rdi,rax
  5c77a4:	call   0x4d483a
  5c77a9:	mov    edi,eax
  5c77ab:	call   0x4d4a00
  5c77b0:	test   eax,eax
  5c77b2:	setne  al
  5c77b5:	test   al,al
  5c77b7:	je     0x5c77c3
  5c77b9:	mov    DWORD PTR [rbp-0x300],0x64
  5c77c3:	mov    rax,QWORD PTR [rbp-0x720]
  5c77ca:	add    rax,0x1c0
  5c77d0:	mov    esi,0x126
  5c77d5:	mov    rdi,rax
  5c77d8:	call   0x4d483a
  5c77dd:	mov    edi,eax
  5c77df:	call   0x4d4a00
  5c77e4:	test   eax,eax
  5c77e6:	setne  al
  5c77e9:	test   al,al
  5c77eb:	je     0x5c7801
  5c77ed:	mov    DWORD PTR [rbp-0x304],0x64
  5c77f7:	mov    DWORD PTR [rbp-0x2fc],0x12
  5c7801:	mov    rax,QWORD PTR [rbp-0x708]
  5c7808:	add    rax,0x1c0
  5c780e:	mov    esi,0x134
  5c7813:	mov    rdi,rax
  5c7816:	call   0x4d483a
  5c781b:	test   eax,eax
  5c781d:	jle    0x5c784f
  5c781f:	mov    rax,QWORD PTR [rbp-0x708]
  5c7826:	mov    edx,DWORD PTR [rax+0xc]
  5c7829:	mov    eax,DWORD PTR [rbp-0x32c]
  5c782f:	mov    esi,eax
  5c7831:	mov    rax,QWORD PTR [rip+0x18c6c90]        # 0x1e8e4c8
  5c7838:	lea    rdi,[rax+0x28]
  5c783c:	call   0x4ca0a4
  5c7841:	cmp    eax,0xc8
  5c7846:	jg     0x5c784f
  5c7848:	mov    eax,0x1
  5c784d:	jmp    0x5c7854
  5c784f:	mov    eax,0x0
  5c7854:	test   al,al
  5c7856:	je     0x5c7a7f
  5c785c:	mov    rax,QWORD PTR [rbp-0x708]
  5c7863:	add    rax,0x1c0
  5c7869:	mov    esi,0x134
  5c786e:	mov    rdi,rax
  5c7871:	call   0x4d483a
  5c7876:	mov    DWORD PTR [rbp-0x2ac],eax
  5c787c:	mov    DWORD PTR [rbp-0x2a8],0x0
  5c7886:	mov    DWORD PTR [rbp-0x2a4],0x0
  5c7890:	mov    eax,DWORD PTR [rbp-0x2ac]
  5c7896:	shr    eax,0x10
  5c7899:	mov    DWORD PTR [rbp-0x2a8],eax
  5c789f:	mov    eax,DWORD PTR [rbp-0x2ac]
  5c78a5:	and    eax,0xffff
  5c78aa:	mov    DWORD PTR [rbp-0x2a4],eax
  5c78b0:	mov    rax,QWORD PTR [rbp-0x720]
  5c78b7:	add    rax,0x1c0
  5c78bd:	mov    esi,0xfc
  5c78c2:	mov    rdi,rax
  5c78c5:	call   0x4d483a
  5c78ca:	mov    DWORD PTR [rbp-0x2a0],eax
  5c78d0:	mov    DWORD PTR [rbp-0x29c],0x0
  5c78da:	mov    eax,DWORD PTR [rbp-0x29c]
  5c78e0:	mov    edx,DWORD PTR [rbp-0x2a0]
  5c78e6:	mov    ebx,edx
  5c78e8:	sub    ebx,eax
  5c78ea:	mov    eax,ebx
  5c78ec:	mov    DWORD PTR [rbp-0x3ec],eax
  5c78f2:	mov    DWORD PTR [rbp-0x3e8],0x64
  5c78fc:	lea    rdx,[rbp-0x3ec]
  5c7903:	lea    rax,[rbp-0x3e8]
  5c790a:	mov    rsi,rdx
  5c790d:	mov    rdi,rax
  5c7910:	call   0x5d816b
  5c7915:	mov    rdx,rax
  5c7918:	mov    DWORD PTR [rbp-0x3e4],0x0
  5c7922:	lea    rax,[rbp-0x3e4]
  5c7929:	mov    rsi,rdx
  5c792c:	mov    rdi,rax
  5c792f:	call   0x4a2a40
  5c7934:	mov    eax,DWORD PTR [rax]
  5c7936:	mov    DWORD PTR [rbp-0x2a0],eax
  5c793c:	mov    eax,0x64
  5c7941:	sub    eax,DWORD PTR [rbp-0x2a0]
  5c7947:	mov    ecx,eax
  5c7949:	imul   ecx,DWORD PTR [rbp-0x2a4]
  5c7950:	mov    edx,0x51eb851f
  5c7955:	mov    eax,ecx
  5c7957:	imul   edx
  5c7959:	sar    edx,0x5
  5c795c:	mov    eax,ecx
  5c795e:	sar    eax,0x1f
  5c7961:	mov    ecx,edx
  5c7963:	sub    ecx,eax
  5c7965:	mov    eax,ecx
  5c7967:	mov    DWORD PTR [rbp-0x2a4],eax
  5c796d:	mov    eax,DWORD PTR [rbp-0x2a4]
  5c7973:	mov    edi,eax
  5c7975:	call   0x4d4a00
  5c797a:	test   eax,eax
  5c797c:	je     0x5c798e
  5c797e:	cmp    DWORD PTR [rbp-0x2a8],0x0
  5c7985:	jle    0x5c798e
  5c7987:	mov    eax,0x1
  5c798c:	jmp    0x5c7993
  5c798e:	mov    eax,0x0
  5c7993:	test   al,al
  5c7995:	je     0x5c7a7f
  5c799b:	mov    DWORD PTR [rbp-0x524],0x0
  5c79a5:	mov    DWORD PTR [rbp-0x528],0x0
  5c79af:	mov    DWORD PTR [rbp-0x52c],0x0
  5c79b9:	mov    DWORD PTR [rbp-0x530],0x0
  5c79c3:	mov    rax,QWORD PTR [rbp-0x720]
  5c79ca:	lea    rdx,[rbp-0x528]
  5c79d1:	lea    rcx,[rbp-0x524]
  5c79d8:	mov    rsi,rcx
  5c79db:	mov    rdi,rax
  5c79de:	call   0x5ffc8a
  5c79e3:	mov    rax,QWORD PTR [rbp-0x708]
  5c79ea:	lea    rdx,[rbp-0x530]
  5c79f1:	lea    rcx,[rbp-0x52c]
  5c79f8:	mov    rsi,rcx
  5c79fb:	mov    rdi,rax
  5c79fe:	call   0x5ffc8a
  5c7a03:	mov    ecx,DWORD PTR [rbp-0x528]
  5c7a09:	mov    edx,DWORD PTR [rbp-0x524]
  5c7a0f:	mov    ebx,DWORD PTR [rbp-0x530]
  5c7a15:	mov    eax,DWORD PTR [rbp-0x52c]
  5c7a1b:	mov    esi,ebx
  5c7a1d:	mov    edi,eax
  5c7a1f:	call   0x516d81
  5c7a24:	mov    DWORD PTR [rbp-0x298],eax
  5c7a2a:	cmp    DWORD PTR [rbp-0x298],0x0
  5c7a31:	js     0x5c7a7f
  5c7a33:	cmp    DWORD PTR [rbp-0x298],0x3f
  5c7a3a:	jg     0x5c7a7f
  5c7a3c:	mov    ecx,DWORD PTR [rbp-0x2a8]
  5c7a42:	mov    edx,DWORD PTR [rbp-0x298]
  5c7a48:	mov    rax,QWORD PTR [rbp-0x720]
  5c7a4f:	mov    DWORD PTR [rsp+0x10],0x0
  5c7a57:	mov    DWORD PTR [rsp+0x8],0x0
  5c7a5f:	mov    DWORD PTR [rsp],0x0
  5c7a66:	mov    r9d,0x0
  5c7a6c:	mov    r8d,0x0
  5c7a72:	mov    esi,0xa
  5c7a77:	mov    rdi,rax
  5c7a7a:	call   0x5aca52
  5c7a7f:	mov    rax,QWORD PTR [rbp-0x708]
  5c7a86:	add    rax,0x1c0
  5c7a8c:	mov    esi,0x18c
  5c7a91:	mov    rdi,rax
  5c7a94:	call   0x4d483a
  5c7a99:	test   eax,eax
  5c7a9b:	je     0x5c7acd
  5c7a9d:	mov    rax,QWORD PTR [rbp-0x708]
  5c7aa4:	mov    edx,DWORD PTR [rax+0xc]
  5c7aa7:	mov    eax,DWORD PTR [rbp-0x32c]
  5c7aad:	mov    esi,eax
  5c7aaf:	mov    rax,QWORD PTR [rip+0x18c6a12]        # 0x1e8e4c8
  5c7ab6:	lea    rdi,[rax+0x28]
  5c7aba:	call   0x4ca0a4
  5c7abf:	cmp    eax,0xc8
  5c7ac4:	jg     0x5c7acd
  5c7ac6:	mov    eax,0x1
  5c7acb:	jmp    0x5c7ad2
  5c7acd:	mov    eax,0x0
  5c7ad2:	test   al,al
  5c7ad4:	je     0x5c7cfd
  5c7ada:	mov    rax,QWORD PTR [rbp-0x708]
  5c7ae1:	add    rax,0x1c0
  5c7ae7:	mov    esi,0x18c
  5c7aec:	mov    rdi,rax
  5c7aef:	call   0x4d483a
  5c7af4:	mov    DWORD PTR [rbp-0x294],eax
  5c7afa:	mov    eax,DWORD PTR [rbp-0x294]
  5c7b00:	shr    eax,0x10
  5c7b03:	mov    DWORD PTR [rbp-0x534],eax
  5c7b09:	mov    eax,DWORD PTR [rbp-0x294]
  5c7b0f:	and    eax,0xffff
  5c7b14:	mov    DWORD PTR [rbp-0x290],eax
  5c7b1a:	cmp    DWORD PTR [rbp-0x290],0x0
  5c7b21:	jg     0x5c7b4c
  5c7b23:	mov    rax,QWORD PTR [rbp-0x708]
  5c7b2a:	add    rax,0x1c0
  5c7b30:	mov    ecx,0x0
  5c7b35:	mov    edx,0x0
  5c7b3a:	mov    esi,0x18c
  5c7b3f:	mov    rdi,rax
  5c7b42:	call   0x60abe0
  5c7b47:	jmp    0x5c7cfd
  5c7b4c:	sub    DWORD PTR [rbp-0x290],0x1
  5c7b53:	mov    eax,DWORD PTR [rbp-0x534]
  5c7b59:	shl    eax,0x10
  5c7b5c:	add    eax,DWORD PTR [rbp-0x290]
  5c7b62:	mov    rdx,QWORD PTR [rbp-0x708]
  5c7b69:	lea    rbx,[rdx+0x1c0]
  5c7b70:	mov    ecx,0x0
  5c7b75:	mov    edx,eax
  5c7b77:	mov    esi,0x18c
  5c7b7c:	mov    rdi,rbx
  5c7b7f:	call   0x60abe0
  5c7b84:	mov    DWORD PTR [rbp-0x538],0x0
  5c7b8e:	mov    rbx,QWORD PTR [rbp-0x708]
  5c7b95:	lea    rcx,[rbp-0x534]
  5c7b9c:	lea    rdx,[rbp-0x538]
  5c7ba3:	mov    rax,QWORD PTR [rbp-0x720]
  5c7baa:	mov    DWORD PTR [rsp+0x8],0x0
  5c7bb2:	mov    QWORD PTR [rsp],0x0
  5c7bba:	mov    r9,rbx
  5c7bbd:	mov    r8,rcx
  5c7bc0:	mov    rcx,rdx
  5c7bc3:	mov    rdx,rax
  5c7bc6:	mov    esi,0x68
  5c7bcb:	mov    rax,QWORD PTR [rip+0x18c4e16]        # 0x1e8c9e8
  5c7bd2:	lea    rdi,[rax+0x38]
  5c7bd6:	call   0x710f22
  5c7bdb:	test   eax,eax
  5c7bdd:	je     0x5c7c37
  5c7bdf:	mov    rbx,QWORD PTR [rbp-0x708]
  5c7be6:	lea    rcx,[rbp-0x534]
  5c7bed:	lea    rdx,[rbp-0x538]
  5c7bf4:	mov    rax,QWORD PTR [rbp-0x720]
  5c7bfb:	mov    DWORD PTR [rsp+0x8],0x0
  5c7c03:	mov    QWORD PTR [rsp],0x0
  5c7c0b:	mov    r9,rbx
  5c7c0e:	mov    r8,rcx
  5c7c11:	mov    rcx,rdx
  5c7c14:	mov    rdx,rax
  5c7c17:	mov    esi,0x107
  5c7c1c:	mov    rax,QWORD PTR [rip+0x18c4dc5]        # 0x1e8c9e8
  5c7c23:	lea    rdi,[rax+0x38]
  5c7c27:	call   0x710f22
  5c7c2c:	test   eax,eax
  5c7c2e:	je     0x5c7c37
  5c7c30:	mov    eax,0x1
  5c7c35:	jmp    0x5c7c3c
  5c7c37:	mov    eax,0x0
  5c7c3c:	test   al,al
  5c7c3e:	je     0x5c7cfd
  5c7c44:	mov    WORD PTR [rbp-0x550],0x68
  5c7c4d:	mov    eax,DWORD PTR [rbp-0x538]
  5c7c53:	mov    DWORD PTR [rbp-0x54c],eax
  5c7c59:	mov    WORD PTR [rbp-0x548],0x107
  5c7c62:	mov    eax,DWORD PTR [rbp-0x538]
  5c7c68:	mov    DWORD PTR [rbp-0x544],eax
  5c7c6e:	mov    rax,QWORD PTR [rbp-0x708]
  5c7c75:	mov    r12d,DWORD PTR [rax+0xc]
  5c7c79:	mov    ebx,DWORD PTR [rbp-0x534]
  5c7c7f:	mov    rax,QWORD PTR [rbp-0x708]
  5c7c86:	add    rax,0x1c0
  5c7c8c:	mov    esi,0x1b1
  5c7c91:	mov    rdi,rax
  5c7c94:	call   0x60e6dc
  5c7c99:	add    eax,0x10000
  5c7c9e:	mov    edx,eax
  5c7ca0:	lea    rcx,[rbp-0x550]
  5c7ca7:	mov    eax,DWORD PTR [rbp-0x32c]
  5c7cad:	mov    DWORD PTR [rsp+0x30],0x0
  5c7cb5:	mov    DWORD PTR [rsp+0x28],0x0
  5c7cbd:	mov    DWORD PTR [rsp+0x20],r12d
  5c7cc2:	mov    DWORD PTR [rsp+0x18],0x0
  5c7cca:	mov    DWORD PTR [rsp+0x10],0x0
  5c7cd2:	mov    DWORD PTR [rsp+0x8],0x1
  5c7cda:	mov    DWORD PTR [rsp],ebx
  5c7cdd:	mov    r9d,0x2
  5c7ce3:	mov    r8,rcx
  5c7ce6:	mov    ecx,0x1
  5c7ceb:	mov    esi,eax
  5c7ced:	mov    rax,QWORD PTR [rip+0x18c4cf4]        # 0x1e8c9e8
  5c7cf4:	lea    rdi,[rax+0x38]
  5c7cf8:	call   0x70f3a4
  5c7cfd:	mov    rax,QWORD PTR [rbp-0x708]
  5c7d04:	add    rax,0x1c0
  5c7d0a:	mov    esi,0x160
  5c7d0f:	mov    rdi,rax
  5c7d12:	call   0x4d483a
  5c7d17:	test   eax,eax
  5c7d19:	je     0x5c7d4b
  5c7d1b:	mov    rax,QWORD PTR [rbp-0x708]
  5c7d22:	mov    edx,DWORD PTR [rax+0xc]
  5c7d25:	mov    eax,DWORD PTR [rbp-0x32c]
  5c7d2b:	mov    esi,eax
  5c7d2d:	mov    rax,QWORD PTR [rip+0x18c6794]        # 0x1e8e4c8
  5c7d34:	lea    rdi,[rax+0x28]
  5c7d38:	call   0x4ca0a4
  5c7d3d:	cmp    eax,0xc8
  5c7d42:	jg     0x5c7d4b
  5c7d44:	mov    eax,0x1
  5c7d49:	jmp    0x5c7d50
  5c7d4b:	mov    eax,0x0
  5c7d50:	test   al,al
  5c7d52:	je     0x5c7f1f
  5c7d58:	mov    rax,QWORD PTR [rbp-0x708]
  5c7d5f:	add    rax,0x1c0
  5c7d65:	mov    esi,0x160
  5c7d6a:	mov    rdi,rax
  5c7d6d:	call   0x4d483a
  5c7d72:	mov    DWORD PTR [rbp-0x28c],eax
  5c7d78:	mov    DWORD PTR [rbp-0x554],0x0
  5c7d82:	mov    DWORD PTR [rbp-0x288],0x0
  5c7d8c:	mov    eax,DWORD PTR [rbp-0x28c]
  5c7d92:	shr    eax,0x10
  5c7d95:	mov    edx,eax
  5c7d97:	mov    rax,QWORD PTR [rip+0x18c672a]        # 0x1e8e4c8
  5c7d9e:	mov    eax,DWORD PTR [rax+0x12ef08]
  5c7da4:	imul   eax,edx
  5c7da7:	mov    DWORD PTR [rbp-0x554],eax
  5c7dad:	mov    eax,DWORD PTR [rbp-0x28c]
  5c7db3:	and    eax,0xffff
  5c7db8:	mov    DWORD PTR [rbp-0x288],eax
  5c7dbe:	call   0x44bee8
  5c7dc3:	mov    edx,eax
  5c7dc5:	sar    edx,0x1f
  5c7dc8:	mov    ecx,edx
  5c7dca:	xor    ecx,eax
  5c7dcc:	sub    ecx,edx
  5c7dce:	mov    edx,0x10624dd3
  5c7dd3:	mov    eax,ecx
  5c7dd5:	imul   edx
  5c7dd7:	sar    edx,0x6
  5c7dda:	mov    eax,ecx
  5c7ddc:	sar    eax,0x1f
  5c7ddf:	mov    ebx,edx
  5c7de1:	sub    ebx,eax
  5c7de3:	mov    eax,ebx
  5c7de5:	imul   eax,eax,0x3e8
  5c7deb:	mov    edx,ecx
  5c7ded:	sub    edx,eax
  5c7def:	mov    eax,edx
  5c7df1:	cmp    eax,DWORD PTR [rbp-0x288]
  5c7df7:	jge    0x5c7e0a
  5c7df9:	mov    eax,DWORD PTR [rbp-0x554]
  5c7dff:	test   eax,eax
  5c7e01:	jle    0x5c7e0a
  5c7e03:	mov    eax,0x1
  5c7e08:	jmp    0x5c7e0f
  5c7e0a:	mov    eax,0x0
  5c7e0f:	test   al,al
  5c7e11:	je     0x5c7f1f
  5c7e17:	mov    DWORD PTR [rbp-0x558],0x0
  5c7e21:	mov    rbx,QWORD PTR [rbp-0x708]
  5c7e28:	lea    rcx,[rbp-0x554]
  5c7e2f:	lea    rdx,[rbp-0x558]
  5c7e36:	mov    rax,QWORD PTR [rbp-0x720]
  5c7e3d:	mov    DWORD PTR [rsp+0x8],0x0
  5c7e45:	mov    QWORD PTR [rsp],0x0
  5c7e4d:	mov    r9,rbx
  5c7e50:	mov    r8,rcx
  5c7e53:	mov    rcx,rdx
  5c7e56:	mov    rdx,rax
  5c7e59:	mov    esi,0x65
  5c7e5e:	mov    rax,QWORD PTR [rip+0x18c4b83]        # 0x1e8c9e8
  5c7e65:	lea    rdi,[rax+0x38]
  5c7e69:	call   0x710f22
  5c7e6e:	test   eax,eax
  5c7e70:	setne  al
  5c7e73:	test   al,al
  5c7e75:	je     0x5c7f1f
  5c7e7b:	mov    WORD PTR [rbp-0x560],0x65
  5c7e84:	mov    eax,DWORD PTR [rbp-0x558]
  5c7e8a:	mov    DWORD PTR [rbp-0x55c],eax
  5c7e90:	mov    rax,QWORD PTR [rbp-0x708]
  5c7e97:	mov    r12d,DWORD PTR [rax+0xc]
  5c7e9b:	mov    ebx,DWORD PTR [rbp-0x554]
  5c7ea1:	mov    rax,QWORD PTR [rbp-0x708]
  5c7ea8:	add    rax,0x1c0
  5c7eae:	mov    esi,0x158
  5c7eb3:	mov    rdi,rax
  5c7eb6:	call   0x60e6dc
  5c7ebb:	add    eax,0x10000
  5c7ec0:	mov    edx,eax
  5c7ec2:	lea    rcx,[rbp-0x560]
  5c7ec9:	mov    eax,DWORD PTR [rbp-0x32c]
  5c7ecf:	mov    DWORD PTR [rsp+0x30],0x0
  5c7ed7:	mov    DWORD PTR [rsp+0x28],0x0
  5c7edf:	mov    DWORD PTR [rsp+0x20],r12d
  5c7ee4:	mov    DWORD PTR [rsp+0x18],0x0
  5c7eec:	mov    DWORD PTR [rsp+0x10],0x0
  5c7ef4:	mov    DWORD PTR [rsp+0x8],0x1
  5c7efc:	mov    DWORD PTR [rsp],ebx
  5c7eff:	mov    r9d,0x1
  5c7f05:	mov    r8,rcx
  5c7f08:	mov    ecx,0x1
  5c7f0d:	mov    esi,eax
  5c7f0f:	mov    rax,QWORD PTR [rip+0x18c4ad2]        # 0x1e8c9e8
  5c7f16:	lea    rdi,[rax+0x38]
  5c7f1a:	call   0x70f3a4
  5c7f1f:	mov    rax,QWORD PTR [rbp-0x708]
  5c7f26:	add    rax,0x1c0
  5c7f2c:	mov    esi,0x17f
  5c7f31:	mov    rdi,rax
  5c7f34:	call   0x4d483a
  5c7f39:	test   eax,eax
  5c7f3b:	je     0x5c7f6d
  5c7f3d:	mov    rax,QWORD PTR [rbp-0x708]
  5c7f44:	mov    edx,DWORD PTR [rax+0xc]
  5c7f47:	mov    eax,DWORD PTR [rbp-0x32c]
  5c7f4d:	mov    esi,eax
  5c7f4f:	mov    rax,QWORD PTR [rip+0x18c6572]        # 0x1e8e4c8
  5c7f56:	lea    rdi,[rax+0x28]
  5c7f5a:	call   0x4ca0a4
  5c7f5f:	cmp    eax,0xc8
  5c7f64:	jg     0x5c7f6d
  5c7f66:	mov    eax,0x1
  5c7f6b:	jmp    0x5c7f72
  5c7f6d:	mov    eax,0x0
  5c7f72:	test   al,al
  5c7f74:	je     0x5c80a2
  5c7f7a:	mov    rax,QWORD PTR [rbp-0x708]
  5c7f81:	add    rax,0x1c0
  5c7f87:	mov    esi,0x17f
  5c7f8c:	mov    rdi,rax
  5c7f8f:	call   0x4d483a
  5c7f94:	mov    DWORD PTR [rbp-0x564],eax
  5c7f9a:	mov    DWORD PTR [rbp-0x568],0x24
  5c7fa4:	mov    rbx,QWORD PTR [rbp-0x708]
  5c7fab:	lea    rcx,[rbp-0x568]
  5c7fb2:	lea    rdx,[rbp-0x564]
  5c7fb9:	mov    rax,QWORD PTR [rbp-0x720]
  5c7fc0:	mov    DWORD PTR [rsp+0x8],0x0
  5c7fc8:	mov    QWORD PTR [rsp],0x0
  5c7fd0:	mov    r9,rbx
  5c7fd3:	mov    r8,rcx
  5c7fd6:	mov    rcx,rdx
  5c7fd9:	mov    rdx,rax
  5c7fdc:	mov    esi,0x44
  5c7fe1:	mov    rax,QWORD PTR [rip+0x18c4a00]        # 0x1e8c9e8
  5c7fe8:	lea    rdi,[rax+0x38]
  5c7fec:	call   0x710f22
  5c7ff1:	test   eax,eax
  5c7ff3:	setne  al
  5c7ff6:	test   al,al
  5c7ff8:	je     0x5c80a2
  5c7ffe:	mov    WORD PTR [rbp-0x570],0x44
  5c8007:	mov    eax,DWORD PTR [rbp-0x564]
  5c800d:	mov    DWORD PTR [rbp-0x56c],eax
  5c8013:	mov    rax,QWORD PTR [rbp-0x708]
  5c801a:	mov    r12d,DWORD PTR [rax+0xc]
  5c801e:	mov    ebx,DWORD PTR [rbp-0x568]
  5c8024:	mov    rax,QWORD PTR [rbp-0x708]
  5c802b:	add    rax,0x1c0
  5c8031:	mov    esi,0x195
  5c8036:	mov    rdi,rax
  5c8039:	call   0x60e6dc
  5c803e:	add    eax,0x10000
  5c8043:	mov    edx,eax
  5c8045:	lea    rcx,[rbp-0x570]
  5c804c:	mov    eax,DWORD PTR [rbp-0x32c]
  5c8052:	mov    DWORD PTR [rsp+0x30],0x0
  5c805a:	mov    DWORD PTR [rsp+0x28],0x0
  5c8062:	mov    DWORD PTR [rsp+0x20],r12d
  5c8067:	mov    DWORD PTR [rsp+0x18],0x0
  5c806f:	mov    DWORD PTR [rsp+0x10],0x0
  5c8077:	mov    DWORD PTR [rsp+0x8],0x1
  5c807f:	mov    DWORD PTR [rsp],ebx
  5c8082:	mov    r9d,0x1
  5c8088:	mov    r8,rcx
  5c808b:	mov    ecx,0x1
  5c8090:	mov    esi,eax
  5c8092:	mov    rax,QWORD PTR [rip+0x18c494f]        # 0x1e8c9e8
  5c8099:	lea    rdi,[rax+0x38]
  5c809d:	call   0x70f3a4
  5c80a2:	mov    rax,QWORD PTR [rbp-0x708]
  5c80a9:	add    rax,0x1c0
  5c80af:	mov    esi,0x180
  5c80b4:	mov    rdi,rax
  5c80b7:	call   0x4d483a
  5c80bc:	test   eax,eax
  5c80be:	je     0x5c80f0
  5c80c0:	mov    rax,QWORD PTR [rbp-0x708]
  5c80c7:	mov    edx,DWORD PTR [rax+0xc]
  5c80ca:	mov    eax,DWORD PTR [rbp-0x32c]
  5c80d0:	mov    esi,eax
  5c80d2:	mov    rax,QWORD PTR [rip+0x18c63ef]        # 0x1e8e4c8
  5c80d9:	lea    rdi,[rax+0x28]
  5c80dd:	call   0x4ca0a4
  5c80e2:	cmp    eax,0xc8
  5c80e7:	jg     0x5c80f0
  5c80e9:	mov    eax,0x1
  5c80ee:	jmp    0x5c80f5
  5c80f0:	mov    eax,0x0
  5c80f5:	test   al,al
  5c80f7:	je     0x5c823a
  5c80fd:	mov    rax,QWORD PTR [rbp-0x708]
  5c8104:	add    rax,0x1c0
  5c810a:	mov    esi,0x180
  5c810f:	mov    rdi,rax
  5c8112:	call   0x4d483a
  5c8117:	mov    DWORD PTR [rbp-0x574],eax
  5c811d:	mov    DWORD PTR [rbp-0x578],0x24
  5c8127:	mov    rbx,QWORD PTR [rbp-0x708]
  5c812e:	lea    rcx,[rbp-0x578]
  5c8135:	lea    rdx,[rbp-0x574]
  5c813c:	mov    rax,QWORD PTR [rbp-0x720]
  5c8143:	mov    DWORD PTR [rsp+0x8],0x0
  5c814b:	mov    QWORD PTR [rsp],0x0
  5c8153:	mov    r9,rbx
  5c8156:	mov    r8,rcx
  5c8159:	mov    rcx,rdx
  5c815c:	mov    rdx,rax
  5c815f:	mov    esi,0xea
  5c8164:	mov    rax,QWORD PTR [rip+0x18c487d]        # 0x1e8c9e8
  5c816b:	lea    rdi,[rax+0x38]
  5c816f:	call   0x710f22
  5c8174:	test   eax,eax
  5c8176:	setne  al
  5c8179:	test   al,al
  5c817b:	je     0x5c823a
  5c8181:	mov    WORD PTR [rbp-0x590],0xea
  5c818a:	mov    eax,DWORD PTR [rbp-0x574]
  5c8190:	mov    DWORD PTR [rbp-0x58c],eax
  5c8196:	mov    WORD PTR [rbp-0x588],0x4b
  5c819f:	mov    eax,DWORD PTR [rbp-0x574]
  5c81a5:	mov    DWORD PTR [rbp-0x584],eax
  5c81ab:	mov    rax,QWORD PTR [rbp-0x708]
  5c81b2:	mov    r12d,DWORD PTR [rax+0xc]
  5c81b6:	mov    ebx,DWORD PTR [rbp-0x578]
  5c81bc:	mov    rax,QWORD PTR [rbp-0x708]
  5c81c3:	add    rax,0x1c0
  5c81c9:	mov    esi,0x196
  5c81ce:	mov    rdi,rax
  5c81d1:	call   0x60e6dc
  5c81d6:	add    eax,0x10000
  5c81db:	mov    edx,eax
  5c81dd:	lea    rcx,[rbp-0x590]
  5c81e4:	mov    eax,DWORD PTR [rbp-0x32c]
  5c81ea:	mov    DWORD PTR [rsp+0x30],0x0
  5c81f2:	mov    DWORD PTR [rsp+0x28],0x0
  5c81fa:	mov    DWORD PTR [rsp+0x20],r12d
  5c81ff:	mov    DWORD PTR [rsp+0x18],0x0
  5c8207:	mov    DWORD PTR [rsp+0x10],0x0
  5c820f:	mov    DWORD PTR [rsp+0x8],0x1
  5c8217:	mov    DWORD PTR [rsp],ebx
  5c821a:	mov    r9d,0x2
  5c8220:	mov    r8,rcx
  5c8223:	mov    ecx,0x1
  5c8228:	mov    esi,eax
  5c822a:	mov    rax,QWORD PTR [rip+0x18c47b7]        # 0x1e8c9e8
  5c8231:	lea    rdi,[rax+0x38]
  5c8235:	call   0x70f3a4
  5c823a:	mov    rax,QWORD PTR [rbp-0x708]
  5c8241:	mov    rdi,rax
  5c8244:	call   0x4b9eee
  5c8249:	test   eax,eax
  5c824b:	setne  al
  5c824e:	test   al,al
  5c8250:	je     0x5c8488
  5c8256:	mov    rax,QWORD PTR [rbp-0x720]
  5c825d:	add    rax,0x1c0
  5c8263:	mov    esi,0x12e
  5c8268:	mov    rdi,rax
  5c826b:	call   0x4d483a
  5c8270:	test   eax,eax
  5c8272:	jle    0x5c8299
  5c8274:	mov    rax,QWORD PTR [rbp-0x720]
  5c827b:	add    rax,0x1c0
  5c8281:	mov    esi,0x130
  5c8286:	mov    rdi,rax
  5c8289:	call   0x4d483a
  5c828e:	test   eax,eax
  5c8290:	jle    0x5c8299
  5c8292:	mov    eax,0x1
  5c8297:	jmp    0x5c829e
  5c8299:	mov    eax,0x0
  5c829e:	test   al,al
  5c82a0:	je     0x5c836f
  5c82a6:	mov    rax,QWORD PTR [rbp-0x720]
  5c82ad:	add    rax,0x1c0
  5c82b3:	mov    esi,0x12e
  5c82b8:	mov    rdi,rax
  5c82bb:	call   0x4d483a
  5c82c0:	mov    edi,eax
  5c82c2:	call   0x4d4a00
  5c82c7:	test   eax,eax
  5c82c9:	setne  al
  5c82cc:	test   al,al
  5c82ce:	je     0x5c836f
  5c82d4:	mov    rax,QWORD PTR [rbp-0x720]
  5c82db:	add    rax,0x1c0
  5c82e1:	mov    esi,0x130
  5c82e6:	mov    rdi,rax
  5c82e9:	call   0x4d483a
  5c82ee:	mov    rdx,QWORD PTR [rbp-0x708]
  5c82f5:	lea    rbx,[rdx+0x1c0]
  5c82fc:	mov    ecx,0x1
  5c8301:	mov    edx,eax
  5c8303:	mov    esi,0x3
  5c8308:	mov    rdi,rbx
  5c830b:	call   0x60abe0
  5c8310:	mov    rax,QWORD PTR [rbp-0x708]
  5c8317:	add    rax,0x1c0
  5c831d:	mov    esi,0x3
  5c8322:	mov    rdi,rax
  5c8325:	call   0x4d483a
  5c832a:	cmp    eax,0xea60
  5c832f:	setg   al
  5c8332:	test   al,al
  5c8334:	je     0x5c835a
  5c8336:	mov    rax,QWORD PTR [rbp-0x708]
  5c833d:	add    rax,0x1c0
  5c8343:	mov    ecx,0x0
  5c8348:	mov    edx,0xea60
  5c834d:	mov    esi,0x3
  5c8352:	mov    rdi,rax
  5c8355:	call   0x60abe0
  5c835a:	mov    rax,QWORD PTR [rbp-0x708]
  5c8361:	add    rax,0x1c0
  5c8367:	mov    rdi,rax
  5c836a:	call   0x60731c
  5c836f:	mov    rax,QWORD PTR [rbp-0x720]
  5c8376:	add    rax,0x1c0
  5c837c:	mov    esi,0x12f
  5c8381:	mov    rdi,rax
  5c8384:	call   0x4d483a
  5c8389:	test   eax,eax
  5c838b:	jle    0x5c83b2
  5c838d:	mov    rax,QWORD PTR [rbp-0x720]
  5c8394:	add    rax,0x1c0
  5c839a:	mov    esi,0x131
  5c839f:	mov    rdi,rax
  5c83a2:	call   0x4d483a
  5c83a7:	test   eax,eax
  5c83a9:	jle    0x5c83b2
  5c83ab:	mov    eax,0x1
  5c83b0:	jmp    0x5c83b7
  5c83b2:	mov    eax,0x0
  5c83b7:	test   al,al
  5c83b9:	je     0x5c8488
  5c83bf:	mov    rax,QWORD PTR [rbp-0x720]
  5c83c6:	add    rax,0x1c0
  5c83cc:	mov    esi,0x12f
  5c83d1:	mov    rdi,rax
  5c83d4:	call   0x4d483a
  5c83d9:	mov    edi,eax
  5c83db:	call   0x4d4a00
  5c83e0:	test   eax,eax
  5c83e2:	setne  al
  5c83e5:	test   al,al
  5c83e7:	je     0x5c8488
  5c83ed:	mov    rax,QWORD PTR [rbp-0x720]
  5c83f4:	add    rax,0x1c0
  5c83fa:	mov    esi,0x131
  5c83ff:	mov    rdi,rax
  5c8402:	call   0x4d483a
  5c8407:	mov    rdx,QWORD PTR [rbp-0x708]
  5c840e:	lea    rbx,[rdx+0x1c0]
  5c8415:	mov    ecx,0x1
  5c841a:	mov    edx,eax
  5c841c:	mov    esi,0x4
  5c8421:	mov    rdi,rbx
  5c8424:	call   0x60abe0
  5c8429:	mov    rax,QWORD PTR [rbp-0x708]
  5c8430:	add    rax,0x1c0
  5c8436:	mov    esi,0x4
  5c843b:	mov    rdi,rax
  5c843e:	call   0x4d483a
  5c8443:	cmp    eax,0xea60
  5c8448:	setg   al
  5c844b:	test   al,al
  5c844d:	je     0x5c8473
  5c844f:	mov    rax,QWORD PTR [rbp-0x708]
  5c8456:	add    rax,0x1c0
  5c845c:	mov    ecx,0x0
  5c8461:	mov    edx,0xea60
  5c8466:	mov    esi,0x4
  5c846b:	mov    rdi,rax
  5c846e:	call   0x60abe0
  5c8473:	mov    rax,QWORD PTR [rbp-0x708]
  5c847a:	add    rax,0x1c0
  5c8480:	mov    rdi,rax
  5c8483:	call   0x60731c
  5c8488:	mov    rax,QWORD PTR [rbp-0x708]
  5c848f:	add    rax,0x1c0
  5c8495:	mov    esi,0x167
  5c849a:	mov    rdi,rax
  5c849d:	call   0x4d483a
  5c84a2:	test   eax,eax
  5c84a4:	setne  al
  5c84a7:	test   al,al
  5c84a9:	je     0x5c863b
  5c84af:	mov    rax,QWORD PTR [rbp-0x708]
  5c84b6:	add    rax,0x1c0
  5c84bc:	mov    esi,0x167
  5c84c1:	mov    rdi,rax
  5c84c4:	call   0x4d483a
  5c84c9:	mov    DWORD PTR [rbp-0x284],eax
  5c84cf:	mov    rax,QWORD PTR [rbp-0x708]
  5c84d6:	add    rax,0x1c0
  5c84dc:	mov    esi,0x165
  5c84e1:	mov    rdi,rax
  5c84e4:	call   0x60e6dc
  5c84e9:	mov    DWORD PTR [rbp-0x280],eax
  5c84ef:	mov    eax,DWORD PTR [rbp-0x284]
  5c84f5:	and    eax,0xffff
  5c84fa:	mov    DWORD PTR [rbp-0x27c],eax
  5c8500:	mov    eax,DWORD PTR [rbp-0x284]
  5c8506:	shr    eax,0x10
  5c8509:	mov    DWORD PTR [rbp-0x278],eax
  5c850f:	mov    WORD PTR [rbp-0x5a0],0x168
  5c8518:	mov    eax,DWORD PTR [rbp-0x280]
  5c851e:	add    eax,0x10000
  5c8523:	mov    ebx,eax
  5c8525:	mov    rax,QWORD PTR [rbp-0x708]
  5c852c:	mov    rdi,rax
  5c852f:	call   0x4d48bc
  5c8534:	lea    rcx,[rbp-0x5a0]
  5c853b:	mov    DWORD PTR [rsp+0x30],0x0
  5c8543:	mov    DWORD PTR [rsp+0x28],0x0
  5c854b:	mov    DWORD PTR [rsp+0x20],0x0
  5c8553:	mov    DWORD PTR [rsp+0x18],0x0
  5c855b:	mov    DWORD PTR [rsp+0x10],0x0
  5c8563:	mov    DWORD PTR [rsp+0x8],0x1
  5c856b:	mov    edx,DWORD PTR [rbp-0x27c]
  5c8571:	mov    DWORD PTR [rsp],edx
  5c8574:	mov    r9d,0x1
  5c857a:	mov    r8,rcx
  5c857d:	mov    ecx,0x1
  5c8582:	mov    edx,ebx
  5c8584:	mov    esi,eax
  5c8586:	mov    rax,QWORD PTR [rip+0x18c445b]        # 0x1e8c9e8
  5c858d:	lea    rdi,[rax+0x38]
  5c8591:	call   0x70f3a4
  5c8596:	mov    WORD PTR [rbp-0x5b0],0x107
  5c859f:	mov    eax,DWORD PTR [rbp-0x280]
  5c85a5:	add    eax,0x10000
  5c85aa:	mov    ebx,eax
  5c85ac:	mov    rax,QWORD PTR [rbp-0x708]
  5c85b3:	mov    rdi,rax
  5c85b6:	call   0x4d48bc
  5c85bb:	lea    rcx,[rbp-0x5b0]
  5c85c2:	mov    DWORD PTR [rsp+0x30],0x0
  5c85ca:	mov    DWORD PTR [rsp+0x28],0x0
  5c85d2:	mov    DWORD PTR [rsp+0x20],0x0
  5c85da:	mov    DWORD PTR [rsp+0x18],0x0
  5c85e2:	mov    DWORD PTR [rsp+0x10],0x0
  5c85ea:	mov    DWORD PTR [rsp+0x8],0x1
  5c85f2:	mov    edx,DWORD PTR [rbp-0x278]
  5c85f8:	mov    DWORD PTR [rsp],edx
  5c85fb:	mov    r9d,0x1
  5c8601:	mov    r8,rcx
  5c8604:	mov    ecx,0x1
  5c8609:	mov    edx,ebx
  5c860b:	mov    esi,eax
  5c860d:	mov    rax,QWORD PTR [rip+0x18c43d4]        # 0x1e8c9e8
  5c8614:	lea    rdi,[rax+0x38]
  5c8618:	call   0x70f3a4
  5c861d:	mov    eax,DWORD PTR [rbp-0x280]
  5c8623:	mov    rdx,QWORD PTR [rbp-0x708]
  5c862a:	add    rdx,0x1c0
  5c8631:	mov    esi,eax
  5c8633:	mov    rdi,rdx
  5c8636:	call   0x60b5cc
  5c863b:	mov    rax,QWORD PTR [rbp-0x708]
  5c8642:	add    rax,0x1c0
  5c8648:	mov    esi,0x174
  5c864d:	mov    rdi,rax
  5c8650:	call   0x4d483a
  5c8655:	test   eax,eax
  5c8657:	setg   al
  5c865a:	test   al,al
  5c865c:	je     0x5c8786
  5c8662:	mov    rax,QWORD PTR [rbp-0x708]
  5c8669:	add    rax,0x1c0
  5c866f:	mov    esi,0x174
  5c8674:	mov    rdi,rax
  5c8677:	call   0x4d483a
  5c867c:	mov    DWORD PTR [rbp-0x5b4],eax
  5c8682:	mov    DWORD PTR [rbp-0x5b8],0x36
  5c868c:	lea    rcx,[rbp-0x5b8]
  5c8693:	lea    rdx,[rbp-0x5b4]
  5c869a:	mov    rax,QWORD PTR [rbp-0x708]
  5c86a1:	mov    DWORD PTR [rsp+0x8],0x0
  5c86a9:	mov    QWORD PTR [rsp],0x0
  5c86b1:	mov    r9d,0x0
  5c86b7:	mov    r8,rcx
  5c86ba:	mov    rcx,rdx
  5c86bd:	mov    rdx,rax
  5c86c0:	mov    esi,0xa0
  5c86c5:	mov    rax,QWORD PTR [rip+0x18c431c]        # 0x1e8c9e8
  5c86cc:	lea    rdi,[rax+0x38]
  5c86d0:	call   0x710f22
  5c86d5:	test   eax,eax
  5c86d7:	setne  al
  5c86da:	test   al,al
  5c86dc:	je     0x5c8786
  5c86e2:	mov    WORD PTR [rbp-0x5c0],0xa0
  5c86eb:	mov    eax,DWORD PTR [rbp-0x5b4]
  5c86f1:	mov    DWORD PTR [rbp-0x5bc],eax
  5c86f7:	mov    rax,QWORD PTR [rbp-0x708]
  5c86fe:	mov    r12d,DWORD PTR [rax+0xc]
  5c8702:	mov    ebx,DWORD PTR [rbp-0x5b8]
  5c8708:	mov    rax,QWORD PTR [rbp-0x708]
  5c870f:	add    rax,0x1c0
  5c8715:	mov    esi,0x17a
  5c871a:	mov    rdi,rax
  5c871d:	call   0x60e6dc
  5c8722:	add    eax,0x10000
  5c8727:	mov    edx,eax
  5c8729:	lea    rcx,[rbp-0x5c0]
  5c8730:	mov    eax,DWORD PTR [rbp-0x32c]
  5c8736:	mov    DWORD PTR [rsp+0x30],0x0
  5c873e:	mov    DWORD PTR [rsp+0x28],0x0
  5c8746:	mov    DWORD PTR [rsp+0x20],r12d
  5c874b:	mov    DWORD PTR [rsp+0x18],0x0
  5c8753:	mov    DWORD PTR [rsp+0x10],0x1
  5c875b:	mov    DWORD PTR [rsp+0x8],0x1
  5c8763:	mov    DWORD PTR [rsp],ebx
  5c8766:	mov    r9d,0x1
  5c876c:	mov    r8,rcx
  5c876f:	mov    ecx,0x1
  5c8774:	mov    esi,eax
  5c8776:	mov    rax,QWORD PTR [rip+0x18c426b]        # 0x1e8c9e8
  5c877d:	lea    rdi,[rax+0x38]
  5c8781:	call   0x70f3a4
  5c8786:	mov    rax,QWORD PTR [rbp-0x708]
  5c878d:	add    rax,0xa60
  5c8793:	mov    rdi,rax
  5c8796:	call   0x4f52bc
  5c879b:	mov    QWORD PTR [rbp-0x5d0],rax
  5c87a2:	jmp    0x5c880a
  5c87a4:	lea    rax,[rbp-0x5d0]
  5c87ab:	mov    rdi,rax
  5c87ae:	call   0x4fb836
  5c87b3:	mov    eax,DWORD PTR [rax]
  5c87b5:	mov    rdx,QWORD PTR [rbp-0x708]
  5c87bc:	add    rdx,0x1c0
  5c87c3:	mov    esi,eax
  5c87c5:	mov    rdi,rdx
  5c87c8:	call   0x60b7a2
  5c87cd:	lea    rax,[rbp-0x5d0]
  5c87d4:	mov    rdi,rax
  5c87d7:	call   0x4fb836
  5c87dc:	mov    eax,DWORD PTR [rax]
  5c87de:	mov    rdx,QWORD PTR [rbp-0x708]
  5c87e5:	add    rdx,0x1c0
  5c87ec:	mov    esi,eax
  5c87ee:	mov    rdi,rdx
  5c87f1:	call   0x60b5cc
  5c87f6:	lea    rax,[rbp-0x5d0]
  5c87fd:	mov    esi,0x0
  5c8802:	mov    rdi,rax
  5c8805:	call   0x5d8036
  5c880a:	mov    rax,QWORD PTR [rbp-0x708]
  5c8811:	add    rax,0xa60
  5c8817:	mov    rdi,rax
  5c881a:	call   0x4f52e2
  5c881f:	mov    QWORD PTR [rbp-0x3e0],rax
  5c8826:	lea    rdx,[rbp-0x3e0]
  5c882d:	lea    rax,[rbp-0x5d0]
  5c8834:	mov    rsi,rdx
  5c8837:	mov    rdi,rax
  5c883a:	call   0x4f534d
  5c883f:	test   al,al
  5c8841:	jne    0x5c87a4
  5c8847:	mov    rax,QWORD PTR [rbp-0x708]
  5c884e:	add    rax,0xa60
  5c8854:	mov    rdi,rax
  5c8857:	call   0x4f5034
  5c885c:	mov    rax,QWORD PTR [rbp-0x720]
  5c8863:	lea    rbx,[rax+0xc30]
  5c886a:	mov    rax,QWORD PTR [rbp-0x708]
  5c8871:	mov    r8d,0x0
  5c8877:	mov    ecx,0x0
  5c887c:	mov    rdx,rax
  5c887f:	mov    esi,0x2
  5c8884:	mov    rdi,rbx
  5c8887:	call   0xb17e64
  5c888c:	mov    rax,QWORD PTR [rbp-0x708]
  5c8893:	lea    rbx,[rax+0xc30]
  5c889a:	mov    rax,QWORD PTR [rbp-0x720]
  5c88a1:	mov    r8d,0x0
  5c88a7:	mov    ecx,0x0
  5c88ac:	mov    rdx,rax
  5c88af:	mov    esi,0x1
  5c88b4:	mov    rdi,rbx
  5c88b7:	call   0xb17e64
  5c88bc:	cmp    DWORD PTR [rbp-0x30c],0xa
  5c88c3:	je     0x5c88d7
  5c88c5:	cmp    DWORD PTR [rbp-0x30c],0x9
  5c88cc:	je     0x5c88d7
  5c88ce:	cmp    DWORD PTR [rbp-0x30c],0xb
  5c88d5:	jne    0x5c8902
  5c88d7:	mov    rdx,QWORD PTR [rbp-0x708]
  5c88de:	mov    rax,QWORD PTR [rbp-0x720]
  5c88e5:	mov    r8d,0x0
  5c88eb:	mov    ecx,0x0
  5c88f0:	mov    rsi,rax
  5c88f3:	mov    rax,QWORD PTR [rip+0x18c5026]        # 0x1e8d920
  5c88fa:	mov    rdi,rax
  5c88fd:	call   0x6c2ae6
  5c8902:	cmp    BYTE PTR [rbp-0x72c],0x0
  5c8909:	je     0x5c892d
  5c890b:	mov    eax,DWORD PTR [rbp-0x334]
  5c8911:	mov    esi,eax
  5c8913:	mov    rax,QWORD PTR [rip+0x18c5006]        # 0x1e8d920
  5c891a:	mov    rdi,rax
  5c891d:	call   0x5d72ae
  5c8922:	test   eax,eax
  5c8924:	je     0x5c892d
  5c8926:	mov    eax,0x1
  5c892b:	jmp    0x5c8932
  5c892d:	mov    eax,0x0
  5c8932:	test   al,al
  5c8934:	je     0x5c8952
  5c8936:	mov    edx,DWORD PTR [rbp-0x308]
  5c893c:	mov    eax,edx
  5c893e:	add    eax,eax
  5c8940:	add    eax,edx
  5c8942:	mov    edx,eax
  5c8944:	shr    edx,0x1f
  5c8947:	lea    eax,[rdx+rax*1]
  5c894a:	sar    eax,1
  5c894c:	mov    DWORD PTR [rbp-0x308],eax
  5c8952:	mov    rax,QWORD PTR [rbp-0x720]
  5c8959:	add    rax,0x1c0
  5c895f:	mov    esi,0x138
  5c8964:	mov    rdi,rax
  5c8967:	call   0x4d483a
  5c896c:	test   eax,eax
  5c896e:	je     0x5c89a4
  5c8970:	mov    eax,DWORD PTR [rbp-0x334]
  5c8976:	mov    esi,eax
  5c8978:	mov    rax,QWORD PTR [rip+0x18c4fa1]        # 0x1e8d920
  5c897f:	mov    rdi,rax
  5c8982:	call   0x5d739c
  5c8987:	mov    esi,eax
  5c8989:	mov    rax,QWORD PTR [rip+0x18c4f90]        # 0x1e8d920
  5c8990:	mov    rdi,rax
  5c8993:	call   0x5d7250
  5c8998:	cmp    eax,0x14
  5c899b:	jne    0x5c89a4
  5c899d:	mov    eax,0x1
  5c89a2:	jmp    0x5c89a9
  5c89a4:	mov    eax,0x0
  5c89a9:	test   al,al
  5c89ab:	je     0x5c89f0
  5c89ad:	mov    rax,QWORD PTR [rbp-0x720]
  5c89b4:	add    rax,0x1c0
  5c89ba:	mov    esi,0x138
  5c89bf:	mov    rdi,rax
  5c89c2:	call   0x4d483a
  5c89c7:	add    eax,0x64
  5c89ca:	mov    ecx,eax
  5c89cc:	imul   ecx,DWORD PTR [rbp-0x308]
  5c89d3:	mov    edx,0x51eb851f
  5c89d8:	mov    eax,ecx
  5c89da:	imul   edx
  5c89dc:	sar    edx,0x5
  5c89df:	mov    eax,ecx
  5c89e1:	sar    eax,0x1f
  5c89e4:	mov    ecx,edx
  5c89e6:	sub    ecx,eax
  5c89e8:	mov    eax,ecx
  5c89ea:	mov    DWORD PTR [rbp-0x308],eax
  5c89f0:	mov    rax,QWORD PTR [rbp-0x720]
  5c89f7:	add    rax,0x1c0
  5c89fd:	mov    esi,0xc1
  5c8a02:	mov    rdi,rax
  5c8a05:	call   0x4d483a
  5c8a0a:	and    eax,0x2
  5c8a0d:	test   eax,eax
  5c8a0f:	je     0x5c8a36
  5c8a11:	mov    rax,QWORD PTR [rbp-0x720]
  5c8a18:	add    rax,0x1c0
  5c8a1e:	mov    esi,0x169
  5c8a23:	mov    rdi,rax
  5c8a26:	call   0x4d483a
  5c8a2b:	test   eax,eax
  5c8a2d:	je     0x5c8a36
  5c8a2f:	mov    eax,0x1
  5c8a34:	jmp    0x5c8a3b
  5c8a36:	mov    eax,0x0
  5c8a3b:	test   al,al
  5c8a3d:	je     0x5c8aa6
  5c8a3f:	mov    rax,QWORD PTR [rbp-0x720]
  5c8a46:	add    rax,0x1c0
  5c8a4c:	mov    esi,0x169
  5c8a51:	mov    rdi,rax
  5c8a54:	call   0x4d483a
  5c8a59:	add    eax,0x64
  5c8a5c:	mov    ecx,eax
  5c8a5e:	imul   ecx,DWORD PTR [rbp-0x308]
  5c8a65:	mov    edx,0x51eb851f
  5c8a6a:	mov    eax,ecx
  5c8a6c:	imul   edx
  5c8a6e:	sar    edx,0x5
  5c8a71:	mov    eax,ecx
  5c8a73:	sar    eax,0x1f
  5c8a76:	mov    ecx,edx
  5c8a78:	sub    ecx,eax
  5c8a7a:	mov    eax,ecx
  5c8a7c:	mov    DWORD PTR [rbp-0x308],eax
  5c8a82:	mov    rax,QWORD PTR [rbp-0x720]
  5c8a89:	add    rax,0x1c0
  5c8a8f:	mov    ecx,0x0
  5c8a94:	mov    edx,0x0
  5c8a99:	mov    esi,0x169
  5c8a9e:	mov    rdi,rax
  5c8aa1:	call   0x60abe0
  5c8aa6:	mov    QWORD PTR [rbp-0x5e0],0x0
  5c8ab1:	mov    eax,DWORD PTR [rbp-0x334]
  5c8ab7:	mov    esi,eax
  5c8ab9:	mov    rax,QWORD PTR [rip+0x18c4e60]        # 0x1e8d920
  5c8ac0:	mov    rdi,rax
  5c8ac3:	call   0x5d739c
  5c8ac8:	mov    DWORD PTR [rbp-0x5dc],eax
  5c8ace:	mov    DWORD PTR [rbp-0x250],0x0
  5c8ad8:	jmp    0x5c8d95
  5c8add:	mov    rax,QWORD PTR [rbp-0x720]
  5c8ae4:	add    rax,0x9c0
  5c8aea:	mov    rdi,rax
  5c8aed:	call   0x4f387e
  5c8af2:	mov    QWORD PTR [rbp-0x3d0],rax
  5c8af9:	mov    edx,DWORD PTR [rbp-0x250]
  5c8aff:	lea    rax,[rbp-0x5e0]
  5c8b06:	movsxd rdx,edx
  5c8b09:	shl    rdx,0x2
  5c8b0d:	lea    rdx,[rax+rdx*1]
  5c8b11:	mov    rax,QWORD PTR [rbp-0x720]
  5c8b18:	add    rax,0x9c0
  5c8b1e:	mov    rsi,rdx
  5c8b21:	mov    rdi,rax
  5c8b24:	call   0x4f3858
  5c8b29:	mov    QWORD PTR [rbp-0x3c0],rax
  5c8b30:	lea    rdx,[rbp-0x3d0]
  5c8b37:	lea    rax,[rbp-0x3c0]
  5c8b3e:	mov    rsi,rdx
  5c8b41:	mov    rdi,rax
  5c8b44:	call   0x54afbe
  5c8b49:	test   al,al
  5c8b4b:	je     0x5c8ba5
  5c8b4d:	mov    edx,DWORD PTR [rbp-0x250]
  5c8b53:	lea    rax,[rbp-0x5e0]
  5c8b5a:	movsxd rdx,edx
  5c8b5d:	shl    rdx,0x2
  5c8b61:	lea    rdx,[rax+rdx*1]
  5c8b65:	mov    rax,QWORD PTR [rbp-0x720]
  5c8b6c:	add    rax,0x9c0
  5c8b72:	mov    rsi,rdx
  5c8b75:	mov    rdi,rax
  5c8b78:	call   0x4f3770
  5c8b7d:	mov    eax,DWORD PTR [rax]
  5c8b7f:	mov    ecx,eax
  5c8b81:	imul   ecx,DWORD PTR [rbp-0x308]
  5c8b88:	mov    edx,0x51eb851f
  5c8b8d:	mov    eax,ecx
  5c8b8f:	imul   edx
  5c8b91:	sar    edx,0x5
  5c8b94:	mov    eax,ecx
  5c8b96:	sar    eax,0x1f
  5c8b99:	mov    ecx,edx
  5c8b9b:	sub    ecx,eax
  5c8b9d:	mov    eax,ecx
  5c8b9f:	add    DWORD PTR [rbp-0x308],eax
  5c8ba5:	mov    rax,QWORD PTR [rbp-0x708]
  5c8bac:	mov    eax,DWORD PTR [rax+0x15c]
  5c8bb2:	test   eax,eax
  5c8bb4:	js     0x5c8c43
  5c8bba:	mov    rax,QWORD PTR [rbp-0x708]
  5c8bc1:	mov    eax,DWORD PTR [rax+0x15c]
  5c8bc7:	cmp    eax,0x4
  5c8bca:	jg     0x5c8c43
  5c8bcc:	mov    rax,QWORD PTR [rbp-0x720]
  5c8bd3:	add    rax,0x9f0
  5c8bd9:	mov    rdi,rax
  5c8bdc:	call   0x4f387e
  5c8be1:	mov    QWORD PTR [rbp-0x3b0],rax
  5c8be8:	mov    edx,DWORD PTR [rbp-0x250]
  5c8bee:	lea    rax,[rbp-0x5e0]
  5c8bf5:	movsxd rdx,edx
  5c8bf8:	shl    rdx,0x2
  5c8bfc:	lea    rdx,[rax+rdx*1]
  5c8c00:	mov    rax,QWORD PTR [rbp-0x720]
  5c8c07:	add    rax,0x9f0
  5c8c0d:	mov    rsi,rdx
  5c8c10:	mov    rdi,rax
  5c8c13:	call   0x4f3858
  5c8c18:	mov    QWORD PTR [rbp-0x3a0],rax
  5c8c1f:	lea    rdx,[rbp-0x3b0]
  5c8c26:	lea    rax,[rbp-0x3a0]
  5c8c2d:	mov    rsi,rdx
  5c8c30:	mov    rdi,rax
  5c8c33:	call   0x54afbe
  5c8c38:	test   al,al
  5c8c3a:	je     0x5c8c43
  5c8c3c:	mov    eax,0x1
  5c8c41:	jmp    0x5c8c48
  5c8c43:	mov    eax,0x0
  5c8c48:	test   al,al
  5c8c4a:	je     0x5c8ca4
  5c8c4c:	mov    edx,DWORD PTR [rbp-0x250]
  5c8c52:	lea    rax,[rbp-0x5e0]
  5c8c59:	movsxd rdx,edx
  5c8c5c:	shl    rdx,0x2
  5c8c60:	lea    rdx,[rax+rdx*1]
  5c8c64:	mov    rax,QWORD PTR [rbp-0x720]
  5c8c6b:	add    rax,0x9f0
  5c8c71:	mov    rsi,rdx
  5c8c74:	mov    rdi,rax
  5c8c77:	call   0x4f3770
  5c8c7c:	mov    eax,DWORD PTR [rax]
  5c8c7e:	mov    ecx,eax
  5c8c80:	imul   ecx,DWORD PTR [rbp-0x308]
  5c8c87:	mov    edx,0x51eb851f
  5c8c8c:	mov    eax,ecx
  5c8c8e:	imul   edx
  5c8c90:	sar    edx,0x5
  5c8c93:	mov    eax,ecx
  5c8c95:	sar    eax,0x1f
  5c8c98:	mov    ecx,edx
  5c8c9a:	sub    ecx,eax
  5c8c9c:	mov    eax,ecx
  5c8c9e:	add    DWORD PTR [rbp-0x308],eax
  5c8ca4:	mov    rax,QWORD PTR [rbp-0x708]
  5c8cab:	mov    eax,DWORD PTR [rax+0x15c]
  5c8cb1:	cmp    eax,0x5
  5c8cb4:	jne    0x5c8d2d
  5c8cb6:	mov    rax,QWORD PTR [rbp-0x720]
  5c8cbd:	add    rax,0xa20
  5c8cc3:	mov    rdi,rax
  5c8cc6:	call   0x4f387e
  5c8ccb:	mov    QWORD PTR [rbp-0x390],rax
  5c8cd2:	mov    edx,DWORD PTR [rbp-0x250]
  5c8cd8:	lea    rax,[rbp-0x5e0]
  5c8cdf:	movsxd rdx,edx
  5c8ce2:	shl    rdx,0x2
  5c8ce6:	lea    rdx,[rax+rdx*1]
  5c8cea:	mov    rax,QWORD PTR [rbp-0x720]
  5c8cf1:	add    rax,0xa20
  5c8cf7:	mov    rsi,rdx
  5c8cfa:	mov    rdi,rax
  5c8cfd:	call   0x4f3858
  5c8d02:	mov    QWORD PTR [rbp-0x380],rax
  5c8d09:	lea    rdx,[rbp-0x390]
  5c8d10:	lea    rax,[rbp-0x380]
  5c8d17:	mov    rsi,rdx
  5c8d1a:	mov    rdi,rax
  5c8d1d:	call   0x54afbe
  5c8d22:	test   al,al
  5c8d24:	je     0x5c8d2d
  5c8d26:	mov    eax,0x1
  5c8d2b:	jmp    0x5c8d32
  5c8d2d:	mov    eax,0x0
  5c8d32:	test   al,al
  5c8d34:	je     0x5c8d8e
  5c8d36:	mov    edx,DWORD PTR [rbp-0x250]
  5c8d3c:	lea    rax,[rbp-0x5e0]
  5c8d43:	movsxd rdx,edx
  5c8d46:	shl    rdx,0x2
  5c8d4a:	lea    rdx,[rax+rdx*1]
  5c8d4e:	mov    rax,QWORD PTR [rbp-0x720]
  5c8d55:	add    rax,0xa20
  5c8d5b:	mov    rsi,rdx
  5c8d5e:	mov    rdi,rax
  5c8d61:	call   0x4f3770
  5c8d66:	mov    eax,DWORD PTR [rax]
  5c8d68:	mov    ecx,eax
  5c8d6a:	imul   ecx,DWORD PTR [rbp-0x308]
  5c8d71:	mov    edx,0x51eb851f
  5c8d76:	mov    eax,ecx
  5c8d78:	imul   edx
  5c8d7a:	sar    edx,0x5
  5c8d7d:	mov    eax,ecx
  5c8d7f:	sar    eax,0x1f
  5c8d82:	mov    ecx,edx
  5c8d84:	sub    ecx,eax
  5c8d86:	mov    eax,ecx
  5c8d88:	add    DWORD PTR [rbp-0x308],eax
  5c8d8e:	add    DWORD PTR [rbp-0x250],0x1
  5c8d95:	mov    eax,DWORD PTR [rbp-0x250]
  5c8d9b:	cmp    eax,0x1
  5c8d9e:	setbe  al
  5c8da1:	test   al,al
  5c8da3:	jne    0x5c8add
  5c8da9:	cmp    DWORD PTR [rbp-0x30c],0xb
  5c8db0:	jne    0x5c8dbc
  5c8db2:	mov    DWORD PTR [rbp-0x324],0x0
  5c8dbc:	mov    DWORD PTR [rbp-0x274],0x0
  5c8dc6:	mov    eax,DWORD PTR [rbp-0x324]
  5c8dcc:	add    eax,0x64
  5c8dcf:	sub    eax,DWORD PTR [rbp+0x18]
  5c8dd2:	mov    ecx,eax
  5c8dd4:	imul   ecx,DWORD PTR [rbp-0x308]
  5c8ddb:	mov    edx,0x51eb851f
  5c8de0:	mov    eax,ecx
  5c8de2:	imul   edx
  5c8de4:	sar    edx,0x5
  5c8de7:	mov    eax,ecx
  5c8de9:	sar    eax,0x1f
  5c8dec:	mov    ecx,edx
  5c8dee:	sub    ecx,eax
  5c8df0:	mov    eax,ecx
  5c8df2:	sub    eax,DWORD PTR [rbp+0x30]
  5c8df5:	mov    DWORD PTR [rbp-0x274],eax
  5c8dfb:	cmp    DWORD PTR [rbp-0x274],0x0
  5c8e02:	jg     0x5c8e0e
  5c8e04:	mov    DWORD PTR [rbp-0x274],0x1
  5c8e0e:	mov    QWORD PTR [rbp-0x270],0x0
  5c8e19:	mov    QWORD PTR [rbp-0x268],0x0
  5c8e24:	mov    rax,QWORD PTR [rbp-0x720]
  5c8e2b:	add    rax,0x1c0
  5c8e31:	mov    esi,0x13a
  5c8e36:	mov    rdi,rax
  5c8e39:	call   0x4d483a
  5c8e3e:	test   eax,eax
  5c8e40:	jle    0x5c8e5b
  5c8e42:	cmp    DWORD PTR [rbp-0x314],0x0
  5c8e49:	je     0x5c8e54
  5c8e4b:	cmp    DWORD PTR [rbp-0x314],0x1
  5c8e52:	jne    0x5c8e5b
  5c8e54:	mov    eax,0x1
  5c8e59:	jmp    0x5c8e60
  5c8e5b:	mov    eax,0x0
  5c8e60:	test   al,al
  5c8e62:	je     0x5c97fc
  5c8e68:	cmp    DWORD PTR [rbp-0x314],0x0
  5c8e6f:	jne    0x5c8ecb
  5c8e71:	mov    rax,QWORD PTR [rbp-0x720]
  5c8e78:	add    rax,0x1c0
  5c8e7e:	mov    esi,0x13a
  5c8e83:	mov    rdi,rax
  5c8e86:	call   0x4d483a
  5c8e8b:	mov    ecx,eax
  5c8e8d:	imul   ecx,DWORD PTR [rbp-0x274]
  5c8e94:	mov    edx,0x51eb851f
  5c8e99:	mov    eax,ecx
  5c8e9b:	imul   edx
  5c8e9d:	sar    edx,0x5
  5c8ea0:	mov    eax,ecx
  5c8ea2:	sar    eax,0x1f
  5c8ea5:	mov    ecx,edx
  5c8ea7:	sub    ecx,eax
  5c8ea9:	mov    eax,ecx
  5c8eab:	mov    DWORD PTR [rbp-0x248],eax
  5c8eb1:	mov    eax,DWORD PTR [rbp-0x248]
  5c8eb7:	mov    edx,DWORD PTR [rbp-0x274]
  5c8ebd:	mov    ebx,edx
  5c8ebf:	sub    ebx,eax
  5c8ec1:	mov    eax,ebx
  5c8ec3:	mov    DWORD PTR [rbp-0x24c],eax
  5c8ec9:	jmp    0x5c8f23
  5c8ecb:	mov    rax,QWORD PTR [rbp-0x720]
  5c8ed2:	add    rax,0x1c0
  5c8ed8:	mov    esi,0x13a
  5c8edd:	mov    rdi,rax
  5c8ee0:	call   0x4d483a
  5c8ee5:	mov    ecx,eax
  5c8ee7:	imul   ecx,DWORD PTR [rbp-0x274]
  5c8eee:	mov    edx,0x51eb851f
  5c8ef3:	mov    eax,ecx
  5c8ef5:	imul   edx
  5c8ef7:	sar    edx,0x5
  5c8efa:	mov    eax,ecx
  5c8efc:	sar    eax,0x1f
  5c8eff:	mov    ecx,edx
  5c8f01:	sub    ecx,eax
  5c8f03:	mov    eax,ecx
  5c8f05:	mov    DWORD PTR [rbp-0x24c],eax
  5c8f0b:	mov    eax,DWORD PTR [rbp-0x24c]
  5c8f11:	mov    edx,DWORD PTR [rbp-0x274]
  5c8f17:	mov    ebx,edx
  5c8f19:	sub    ebx,eax
  5c8f1b:	mov    eax,ebx
  5c8f1d:	mov    DWORD PTR [rbp-0x248],eax
  5c8f23:	mov    DWORD PTR [rbp-0x244],0x0
  5c8f2d:	mov    DWORD PTR [rbp-0x240],0x0
  5c8f37:	mov    DWORD PTR [rbp-0x23c],0x0
  5c8f41:	mov    DWORD PTR [rbp-0x238],0x0
  5c8f4b:	mov    DWORD PTR [rbp-0x234],0x0
  5c8f55:	mov    rax,QWORD PTR [rbp-0x720]
  5c8f5c:	mov    rdi,rax
  5c8f5f:	call   0x4b9eee
  5c8f64:	test   eax,eax
  5c8f66:	je     0x5c8fcb
  5c8f68:	mov    rax,QWORD PTR [rbp-0x708]
  5c8f6f:	mov    rdi,rax
  5c8f72:	call   0x4b9eee
  5c8f77:	test   eax,eax
  5c8f79:	je     0x5c8fcb
  5c8f7b:	mov    rax,QWORD PTR [rbp-0x720]
  5c8f82:	movzx  edx,WORD PTR [rax+0xd6]
  5c8f89:	mov    rax,QWORD PTR [rbp-0x708]
  5c8f90:	movzx  eax,WORD PTR [rax+0xd6]
  5c8f97:	cmp    dx,ax
  5c8f9a:	jle    0x5c8fcb
  5c8f9c:	mov    rax,QWORD PTR [rbp-0x720]
  5c8fa3:	movzx  eax,WORD PTR [rax+0xd6]
  5c8faa:	cmp    ax,0x4f
  5c8fae:	jle    0x5c8fcb
  5c8fb0:	mov    rax,QWORD PTR [rbp-0x708]
  5c8fb7:	movzx  eax,WORD PTR [rax+0xd6]
  5c8fbe:	cmp    ax,0x4a
  5c8fc2:	jle    0x5c8fcb
  5c8fc4:	mov    eax,0x1
  5c8fc9:	jmp    0x5c8fd0
  5c8fcb:	mov    eax,0x0
  5c8fd0:	test   al,al
  5c8fd2:	je     0x5c902c
  5c8fd4:	mov    rax,QWORD PTR [rbp-0x720]
  5c8fdb:	movzx  eax,WORD PTR [rax+0xd6]
  5c8fe2:	movsx  edx,ax
  5c8fe5:	mov    rax,QWORD PTR [rbp-0x708]
  5c8fec:	movzx  eax,WORD PTR [rax+0xd6]
  5c8ff3:	cwde
  5c8ff4:	mov    ecx,edx
  5c8ff6:	sub    ecx,eax
  5c8ff8:	mov    eax,ecx
  5c8ffa:	mov    DWORD PTR [rbp-0x22c],eax
  5c9000:	mov    edx,DWORD PTR [rbp-0x22c]
  5c9006:	mov    eax,edx
  5c9008:	add    eax,eax
  5c900a:	add    eax,edx
  5c900c:	mov    DWORD PTR [rbp-0x23c],eax
  5c9012:	add    DWORD PTR [rbp-0x23c],0x7
  5c9019:	cmp    DWORD PTR [rbp-0x23c],0x19
  5c9020:	jle    0x5c902c
  5c9022:	mov    DWORD PTR [rbp-0x23c],0x19
  5c902c:	mov    rax,QWORD PTR [rbp-0x720]
  5c9033:	mov    rdi,rax
  5c9036:	call   0x4b9eee
  5c903b:	test   eax,eax
  5c903d:	je     0x5c9059
  5c903f:	mov    rax,QWORD PTR [rbp-0x708]
  5c9046:	mov    rdi,rax
  5c9049:	call   0x4b9eee
  5c904e:	test   eax,eax
  5c9050:	je     0x5c9059
  5c9052:	mov    eax,0x1
  5c9057:	jmp    0x5c905e
  5c9059:	mov    eax,0x0
  5c905e:	test   al,al
  5c9060:	je     0x5c90a2
  5c9062:	mov    rax,QWORD PTR [rbp-0x720]
  5c9069:	add    rax,0x1c0
  5c906f:	mov    esi,0x1d6
  5c9074:	mov    rdi,rax
  5c9077:	call   0x4d483a
  5c907c:	mov    DWORD PTR [rbp-0x234],eax
  5c9082:	mov    rax,QWORD PTR [rbp-0x720]
  5c9089:	add    rax,0x1c0
  5c908f:	mov    esi,0x1d7
  5c9094:	mov    rdi,rax
  5c9097:	call   0x4d483a
  5c909c:	mov    DWORD PTR [rbp-0x238],eax
  5c90a2:	mov    rax,QWORD PTR [rbp-0x708]
  5c90a9:	add    rax,0x1c0
  5c90af:	mov    esi,0x1b
  5c90b4:	mov    rdi,rax
  5c90b7:	call   0x4d483a
  5c90bc:	mov    ebx,eax
  5c90be:	mov    rax,QWORD PTR [rbp-0x720]
  5c90c5:	add    rax,0x1c0
  5c90cb:	mov    esi,0xd1
  5c90d0:	mov    rdi,rax
  5c90d3:	call   0x4d483a
  5c90d8:	mov    edx,0x64
  5c90dd:	mov    ecx,edx
  5c90df:	sub    ecx,eax
  5c90e1:	mov    eax,ecx
  5c90e3:	sub    eax,DWORD PTR [rbp-0x23c]
  5c90e9:	sub    eax,DWORD PTR [rbp-0x234]
  5c90ef:	mov    ecx,ebx
  5c90f1:	imul   ecx,eax
  5c90f4:	mov    edx,0x51eb851f
  5c90f9:	mov    eax,ecx
  5c90fb:	imul   edx
  5c90fd:	sar    edx,0x5
  5c9100:	mov    eax,ecx
  5c9102:	sar    eax,0x1f
  5c9105:	mov    ecx,edx
  5c9107:	sub    ecx,eax
  5c9109:	mov    eax,ecx
  5c910b:	mov    DWORD PTR [rbp-0x244],eax
  5c9111:	mov    rax,QWORD PTR [rbp-0x708]
  5c9118:	add    rax,0x1c0
  5c911e:	mov    esi,0x1a
  5c9123:	mov    rdi,rax
  5c9126:	call   0x4d483a
  5c912b:	mov    ebx,eax
  5c912d:	mov    rax,QWORD PTR [rbp-0x720]
  5c9134:	add    rax,0x1c0
  5c913a:	mov    esi,0xd1
  5c913f:	mov    rdi,rax
  5c9142:	call   0x4d483a
  5c9147:	mov    edx,0x64
  5c914c:	mov    ecx,edx
  5c914e:	sub    ecx,eax
  5c9150:	mov    eax,ecx
  5c9152:	sub    eax,DWORD PTR [rbp-0x23c]
  5c9158:	sub    eax,DWORD PTR [rbp-0x238]
  5c915e:	mov    ecx,ebx
  5c9160:	imul   ecx,eax
  5c9163:	mov    edx,0x51eb851f
  5c9168:	mov    eax,ecx
  5c916a:	imul   edx
  5c916c:	sar    edx,0x5
  5c916f:	mov    eax,ecx
  5c9171:	sar    eax,0x1f
  5c9174:	mov    ecx,edx
  5c9176:	sub    ecx,eax
  5c9178:	mov    eax,ecx
  5c917a:	mov    DWORD PTR [rbp-0x240],eax
  5c9180:	mov    rax,QWORD PTR [rbp-0x708]
  5c9187:	add    rax,0x1c0
  5c918d:	mov    esi,0x9e
  5c9192:	mov    rdi,rax
  5c9195:	call   0x4d483a
  5c919a:	mov    edx,eax
  5c919c:	imul   edx,DWORD PTR [rbp-0x24c]
  5c91a3:	mov    eax,0x64
  5c91a8:	sub    eax,DWORD PTR [rbp-0x23c]
  5c91ae:	sub    eax,DWORD PTR [rbp-0x234]
  5c91b4:	mov    ecx,edx
  5c91b6:	imul   ecx,eax
  5c91b9:	mov    edx,0x68db8bad
  5c91be:	mov    eax,ecx
  5c91c0:	imul   edx
  5c91c2:	sar    edx,0xc
  5c91c5:	mov    eax,ecx
  5c91c7:	sar    eax,0x1f
  5c91ca:	mov    ecx,edx
  5c91cc:	sub    ecx,eax
  5c91ce:	mov    eax,ecx
  5c91d0:	add    DWORD PTR [rbp-0x244],eax
  5c91d6:	mov    rax,QWORD PTR [rbp-0x708]
  5c91dd:	add    rax,0x1c0
  5c91e3:	mov    esi,0x9d
  5c91e8:	mov    rdi,rax
  5c91eb:	call   0x4d483a
  5c91f0:	mov    edx,eax
  5c91f2:	imul   edx,DWORD PTR [rbp-0x248]
  5c91f9:	mov    eax,0x64
  5c91fe:	sub    eax,DWORD PTR [rbp-0x23c]
  5c9204:	sub    eax,DWORD PTR [rbp-0x238]
  5c920a:	mov    ecx,edx
  5c920c:	imul   ecx,eax
  5c920f:	mov    edx,0x68db8bad
  5c9214:	mov    eax,ecx
  5c9216:	imul   edx
  5c9218:	sar    edx,0xc
  5c921b:	mov    eax,ecx
  5c921d:	sar    eax,0x1f
  5c9220:	mov    ecx,edx
  5c9222:	sub    ecx,eax
  5c9224:	mov    eax,ecx
  5c9226:	add    DWORD PTR [rbp-0x240],eax
  5c922c:	mov    rax,QWORD PTR [rbp-0x708]
  5c9233:	mov    eax,DWORD PTR [rax+0x15c]
  5c9239:	cmp    eax,0x5
  5c923c:	jne    0x5c9328
  5c9242:	mov    rax,QWORD PTR [rbp-0x720]
  5c9249:	mov    eax,DWORD PTR [rax+0x15c]
  5c924f:	cmp    eax,0x5
  5c9252:	jne    0x5c9328
  5c9258:	mov    eax,DWORD PTR [rbp-0x24c]
  5c925e:	imul   ecx,eax,0x55
  5c9261:	mov    edx,0x51eb851f
  5c9266:	mov    eax,ecx
  5c9268:	imul   edx
  5c926a:	sar    edx,0x5
  5c926d:	mov    eax,ecx
  5c926f:	sar    eax,0x1f
  5c9272:	mov    ecx,edx
  5c9274:	sub    ecx,eax
  5c9276:	mov    eax,ecx
  5c9278:	cmp    eax,DWORD PTR [rbp-0x244]
  5c927e:	jge    0x5c92a6
  5c9280:	mov    eax,DWORD PTR [rbp-0x24c]
  5c9286:	imul   ecx,eax,0x55
  5c9289:	mov    edx,0x51eb851f
  5c928e:	mov    eax,ecx
  5c9290:	imul   edx
  5c9292:	sar    edx,0x5
  5c9295:	mov    eax,ecx
  5c9297:	sar    eax,0x1f
  5c929a:	mov    ecx,edx
  5c929c:	sub    ecx,eax
  5c929e:	mov    eax,ecx
  5c92a0:	mov    DWORD PTR [rbp-0x244],eax
  5c92a6:	mov    eax,0x0
  5c92ab:	cmp    DWORD PTR [rbp-0x244],0x0
  5c92b2:	cmovns eax,DWORD PTR [rbp-0x244]
  5c92b9:	mov    DWORD PTR [rbp-0x244],eax
  5c92bf:	mov    eax,DWORD PTR [rbp-0x248]
  5c92c5:	imul   ecx,eax,0x55
  5c92c8:	mov    edx,0x51eb851f
  5c92cd:	mov    eax,ecx
  5c92cf:	imul   edx
  5c92d1:	sar    edx,0x5
  5c92d4:	mov    eax,ecx
  5c92d6:	sar    eax,0x1f
  5c92d9:	mov    ecx,edx
  5c92db:	sub    ecx,eax
  5c92dd:	mov    eax,ecx
  5c92df:	cmp    eax,DWORD PTR [rbp-0x240]
  5c92e5:	jge    0x5c930d
  5c92e7:	mov    eax,DWORD PTR [rbp-0x248]
  5c92ed:	imul   ecx,eax,0x55
  5c92f0:	mov    edx,0x51eb851f
  5c92f5:	mov    eax,ecx
  5c92f7:	imul   edx
  5c92f9:	sar    edx,0x5
  5c92fc:	mov    eax,ecx
  5c92fe:	sar    eax,0x1f
  5c9301:	mov    ecx,edx
  5c9303:	sub    ecx,eax
  5c9305:	mov    eax,ecx
  5c9307:	mov    DWORD PTR [rbp-0x240],eax
  5c930d:	mov    eax,0x0
  5c9312:	cmp    DWORD PTR [rbp-0x240],0x0
  5c9319:	cmovns eax,DWORD PTR [rbp-0x240]
  5c9320:	mov    DWORD PTR [rbp-0x240],eax
  5c9326:	jmp    0x5c939e
  5c9328:	mov    eax,0x0
  5c932d:	cmp    DWORD PTR [rbp-0x240],0x0
  5c9334:	cmovns eax,DWORD PTR [rbp-0x240]
  5c933b:	mov    DWORD PTR [rbp-0x240],eax
  5c9341:	mov    eax,0x0
  5c9346:	cmp    DWORD PTR [rbp-0x244],0x0
  5c934d:	cmovns eax,DWORD PTR [rbp-0x244]
  5c9354:	mov    DWORD PTR [rbp-0x244],eax
  5c935a:	mov    eax,DWORD PTR [rbp-0x240]
  5c9360:	cmp    eax,DWORD PTR [rbp-0x248]
  5c9366:	jge    0x5c9370
  5c9368:	mov    eax,DWORD PTR [rbp-0x240]
  5c936e:	jmp    0x5c9376
  5c9370:	mov    eax,DWORD PTR [rbp-0x248]
  5c9376:	mov    DWORD PTR [rbp-0x240],eax
  5c937c:	mov    eax,DWORD PTR [rbp-0x244]
  5c9382:	cmp    eax,DWORD PTR [rbp-0x24c]
  5c9388:	jge    0x5c9392
  5c938a:	mov    eax,DWORD PTR [rbp-0x244]
  5c9390:	jmp    0x5c9398
  5c9392:	mov    eax,DWORD PTR [rbp-0x24c]
  5c9398:	mov    DWORD PTR [rbp-0x244],eax
  5c939e:	mov    eax,DWORD PTR [rbp-0x244]
  5c93a4:	mov    edx,DWORD PTR [rbp-0x24c]
  5c93aa:	mov    ebx,edx
  5c93ac:	sub    ebx,eax
  5c93ae:	mov    eax,ebx
  5c93b0:	add    eax,DWORD PTR [rbp-0x248]
  5c93b6:	sub    eax,DWORD PTR [rbp-0x240]
  5c93bc:	cdqe
  5c93be:	mov    QWORD PTR [rbp-0x270],rax
  5c93c5:	mov    eax,DWORD PTR [rbp-0x244]
  5c93cb:	mov    edx,DWORD PTR [rbp-0x24c]
  5c93d1:	mov    ecx,edx
  5c93d3:	sub    ecx,eax
  5c93d5:	mov    eax,DWORD PTR [rbp-0x240]
  5c93db:	mov    edx,DWORD PTR [rbp-0x248]
  5c93e1:	mov    ebx,edx
  5c93e3:	sub    ebx,eax
  5c93e5:	mov    eax,ebx
  5c93e7:	cmp    ecx,eax
  5c93e9:	setl   dl
  5c93ec:	mov    rax,QWORD PTR [rbp-0x708]
  5c93f3:	mov    BYTE PTR [rax+0x1250],dl
  5c93f9:	mov    rax,QWORD PTR [rbp-0x708]
  5c9400:	add    rax,0x1c0
  5c9406:	mov    esi,0xef
  5c940b:	mov    rdi,rax
  5c940e:	call   0x4d483a
  5c9413:	mov    DWORD PTR [rbp-0x230],eax
  5c9419:	cmp    DWORD PTR [rbp-0x230],0x0
  5c9420:	je     0x5c943c
  5c9422:	cmp    DWORD PTR [rbp-0x230],0x0
  5c9429:	jle    0x5c94a0
  5c942b:	mov    eax,DWORD PTR [rbp-0x230]
  5c9431:	mov    edi,eax
  5c9433:	call   0x4d4a00
  5c9438:	test   eax,eax
  5c943a:	je     0x5c94a0
  5c943c:	mov    rax,QWORD PTR [rbp-0x718]
  5c9443:	mov    rax,QWORD PTR [rax]
  5c9446:	add    rax,0x10
  5c944a:	mov    rax,QWORD PTR [rax]
  5c944d:	mov    rdx,QWORD PTR [rbp-0x718]
  5c9454:	mov    esi,0x6
  5c9459:	mov    rdi,rdx
  5c945c:	call   rax
  5c945e:	cmp    eax,0x3
  5c9461:	jg     0x5c94a0
  5c9463:	mov    rax,QWORD PTR [rbp-0x718]
  5c946a:	mov    rax,QWORD PTR [rax]
  5c946d:	add    rax,0x20
  5c9471:	mov    rax,QWORD PTR [rax]
  5c9474:	mov    rdx,QWORD PTR [rbp-0x708]
  5c947b:	mov    rbx,QWORD PTR [rbp-0x718]
  5c9482:	mov    rcx,rdx
  5c9485:	mov    edx,DWORD PTR [rbp+0x10]
  5c9488:	mov    esi,0x3
  5c948d:	mov    rdi,rbx
  5c9490:	call   rax
  5c9492:	cmp    eax,0xc7
  5c9497:	jg     0x5c94a0
  5c9499:	mov    eax,0x1
  5c949e:	jmp    0x5c94a5
  5c94a0:	mov    eax,0x0
  5c94a5:	test   al,al
  5c94a7:	je     0x5c9fad
  5c94ad:	mov    DWORD PTR [rbp-0x228],0x0
  5c94b7:	cmp    DWORD PTR [rbp-0x24c],0x0
  5c94be:	jle    0x5c9578
  5c94c4:	mov    rax,QWORD PTR [rbp-0x708]
  5c94cb:	add    rax,0x1c0
  5c94d1:	mov    esi,0x48
  5c94d6:	mov    rdi,rax
  5c94d9:	call   0x4d483a
  5c94de:	mov    DWORD PTR [rbp-0x21c],eax
  5c94e4:	cmp    DWORD PTR [rbp-0x21c],0x0
  5c94eb:	jns    0x5c94f7
  5c94ed:	mov    DWORD PTR [rbp-0x21c],0x0
  5c94f7:	mov    rax,QWORD PTR [rbp-0x708]
  5c94fe:	add    rax,0x1c0
  5c9504:	mov    esi,0x46
  5c9509:	mov    rdi,rax
  5c950c:	call   0x4d483a
  5c9511:	mov    DWORD PTR [rbp-0x218],eax
  5c9517:	cmp    DWORD PTR [rbp-0x218],0x0
  5c951e:	jns    0x5c952a
  5c9520:	mov    DWORD PTR [rbp-0x218],0x0
  5c952a:	mov    eax,DWORD PTR [rbp-0x24c]
  5c9530:	mov    ecx,eax
  5c9532:	imul   ecx,DWORD PTR [rbp-0x218]
  5c9539:	mov    edx,0x51eb851f
  5c953e:	mov    eax,ecx
  5c9540:	imul   edx
  5c9542:	sar    edx,0x5
  5c9545:	mov    eax,ecx
  5c9547:	sar    eax,0x1f
  5c954a:	mov    ecx,edx
  5c954c:	sub    ecx,eax
  5c954e:	mov    eax,ecx
  5c9550:	add    eax,DWORD PTR [rbp-0x21c]
  5c9556:	mov    DWORD PTR [rbp-0x228],eax
  5c955c:	cmp    DWORD PTR [rbp-0x228],0x0
  5c9563:	jne    0x5c9578
  5c9565:	cmp    DWORD PTR [rbp-0x218],0x0
  5c956c:	jle    0x5c9578
  5c956e:	mov    DWORD PTR [rbp-0x228],0x1
  5c9578:	mov    DWORD PTR [rbp-0x224],0x0
  5c9582:	cmp    DWORD PTR [rbp-0x248],0x0
  5c9589:	jle    0x5c9643
  5c958f:	mov    rax,QWORD PTR [rbp-0x708]
  5c9596:	add    rax,0x1c0
  5c959c:	mov    esi,0x47
  5c95a1:	mov    rdi,rax
  5c95a4:	call   0x4d483a
  5c95a9:	mov    DWORD PTR [rbp-0x214],eax
  5c95af:	cmp    DWORD PTR [rbp-0x214],0x0
  5c95b6:	jns    0x5c95c2
  5c95b8:	mov    DWORD PTR [rbp-0x214],0x0
  5c95c2:	mov    rax,QWORD PTR [rbp-0x708]
  5c95c9:	add    rax,0x1c0
  5c95cf:	mov    esi,0x45
  5c95d4:	mov    rdi,rax
  5c95d7:	call   0x4d483a
  5c95dc:	mov    DWORD PTR [rbp-0x210],eax
  5c95e2:	cmp    DWORD PTR [rbp-0x210],0x0
  5c95e9:	jns    0x5c95f5
  5c95eb:	mov    DWORD PTR [rbp-0x210],0x0
  5c95f5:	mov    eax,DWORD PTR [rbp-0x248]
  5c95fb:	mov    ecx,eax
  5c95fd:	imul   ecx,DWORD PTR [rbp-0x210]
  5c9604:	mov    edx,0x51eb851f
  5c9609:	mov    eax,ecx
  5c960b:	imul   edx
  5c960d:	sar    edx,0x5
  5c9610:	mov    eax,ecx
  5c9612:	sar    eax,0x1f
  5c9615:	mov    ecx,edx
  5c9617:	sub    ecx,eax
  5c9619:	mov    eax,ecx
  5c961b:	add    eax,DWORD PTR [rbp-0x214]
  5c9621:	mov    DWORD PTR [rbp-0x224],eax
  5c9627:	cmp    DWORD PTR [rbp-0x224],0x0
  5c962e:	jne    0x5c9643
  5c9630:	cmp    DWORD PTR [rbp-0x210],0x0
  5c9637:	jle    0x5c9643
  5c9639:	mov    DWORD PTR [rbp-0x224],0x1
  5c9643:	mov    eax,DWORD PTR [rbp-0x224]
  5c9649:	mov    edx,DWORD PTR [rbp-0x228]
  5c964f:	lea    eax,[rdx+rax*1]
  5c9652:	mov    DWORD PTR [rbp-0x220],eax
  5c9658:	cmp    DWORD PTR [rbp-0x220],0x1
  5c965f:	jle    0x5c9fad
  5c9665:	mov    rax,QWORD PTR [rbp-0x720]
  5c966c:	add    rax,0x1c0
  5c9672:	mov    esi,0x9e
  5c9677:	mov    rdi,rax
  5c967a:	call   0x4d483a
  5c967f:	mov    edx,0x64
  5c9684:	mov    ebx,edx
  5c9686:	sub    ebx,eax
  5c9688:	mov    eax,ebx
  5c968a:	mov    ecx,eax
  5c968c:	imul   ecx,DWORD PTR [rbp-0x228]
  5c9693:	mov    edx,0x51eb851f
  5c9698:	mov    eax,ecx
  5c969a:	imul   edx
  5c969c:	sar    edx,0x5
  5c969f:	mov    eax,ecx
  5c96a1:	sar    eax,0x1f
  5c96a4:	mov    ebx,edx
  5c96a6:	sub    ebx,eax
  5c96a8:	mov    rax,QWORD PTR [rbp-0x720]
  5c96af:	add    rax,0x1c0
  5c96b5:	mov    esi,0x1b
  5c96ba:	mov    rdi,rax
  5c96bd:	call   0x4d483a
  5c96c2:	mov    edx,ebx
  5c96c4:	sub    edx,eax
  5c96c6:	mov    eax,edx
  5c96c8:	cdqe
  5c96ca:	mov    QWORD PTR [rbp-0x268],rax
  5c96d1:	cmp    QWORD PTR [rbp-0x268],0x0
  5c96d9:	jg     0x5c96e6
  5c96db:	mov    QWORD PTR [rbp-0x268],0x0
  5c96e6:	mov    rax,QWORD PTR [rbp-0x720]
  5c96ed:	add    rax,0x1c0
  5c96f3:	mov    esi,0x9d
  5c96f8:	mov    rdi,rax
  5c96fb:	call   0x4d483a
  5c9700:	mov    edx,0x64
  5c9705:	mov    ecx,edx
  5c9707:	sub    ecx,eax
  5c9709:	mov    eax,ecx
  5c970b:	mov    ecx,eax
  5c970d:	imul   ecx,DWORD PTR [rbp-0x224]
  5c9714:	mov    edx,0x51eb851f
  5c9719:	mov    eax,ecx
  5c971b:	imul   edx
  5c971d:	sar    edx,0x5
  5c9720:	mov    eax,ecx
  5c9722:	sar    eax,0x1f
  5c9725:	mov    ebx,edx
  5c9727:	sub    ebx,eax
  5c9729:	mov    rax,QWORD PTR [rbp-0x720]
  5c9730:	add    rax,0x1c0
  5c9736:	mov    esi,0x1a
  5c973b:	mov    rdi,rax
  5c973e:	call   0x4d483a
  5c9743:	mov    edx,ebx
  5c9745:	sub    edx,eax
  5c9747:	mov    eax,edx
  5c9749:	cdqe
  5c974b:	add    QWORD PTR [rbp-0x268],rax
  5c9752:	cmp    QWORD PTR [rbp-0x268],0x0
  5c975a:	jg     0x5c9767
  5c975c:	mov    QWORD PTR [rbp-0x268],0x1
  5c9767:	mov    rax,QWORD PTR [rbp-0x708]
  5c976e:	mov    eax,DWORD PTR [rax+0x15c]
  5c9774:	cmp    eax,0x5
  5c9777:	jne    0x5c9fad
  5c977d:	mov    rax,QWORD PTR [rbp-0x720]
  5c9784:	mov    eax,DWORD PTR [rax+0x15c]
  5c978a:	cmp    eax,0x5
  5c978d:	jne    0x5c9fad
  5c9793:	mov    edx,DWORD PTR [rbp-0x220]
  5c9799:	mov    eax,edx
  5c979b:	shl    eax,0x4
  5c979e:	mov    ecx,eax
  5c97a0:	sub    ecx,edx
  5c97a2:	mov    edx,0x51eb851f
  5c97a7:	mov    eax,ecx
  5c97a9:	imul   edx
  5c97ab:	sar    edx,0x5
  5c97ae:	mov    eax,ecx
  5c97b0:	sar    eax,0x1f
  5c97b3:	mov    ecx,edx
  5c97b5:	sub    ecx,eax
  5c97b7:	mov    eax,ecx
  5c97b9:	cdqe
  5c97bb:	cmp    rax,QWORD PTR [rbp-0x268]
  5c97c2:	jle    0x5c9fad
  5c97c8:	mov    edx,DWORD PTR [rbp-0x220]
  5c97ce:	mov    eax,edx
  5c97d0:	shl    eax,0x4
  5c97d3:	mov    ecx,eax
  5c97d5:	sub    ecx,edx
  5c97d7:	mov    edx,0x51eb851f
  5c97dc:	mov    eax,ecx
  5c97de:	imul   edx
  5c97e0:	sar    edx,0x5
  5c97e3:	mov    eax,ecx
  5c97e5:	sar    eax,0x1f
  5c97e8:	mov    ecx,edx
  5c97ea:	sub    ecx,eax
  5c97ec:	mov    eax,ecx
  5c97ee:	cdqe
  5c97f0:	mov    QWORD PTR [rbp-0x268],rax
  5c97f7:	jmp    0x5c9fad
  5c97fc:	mov    DWORD PTR [rbp-0x20c],0x0
  5c9806:	mov    DWORD PTR [rbp-0x208],0x0
  5c9810:	mov    DWORD PTR [rbp-0x204],0x0
  5c981a:	mov    DWORD PTR [rbp-0x200],0x0
  5c9824:	mov    rax,QWORD PTR [rbp-0x720]
  5c982b:	mov    rdi,rax
  5c982e:	call   0x4b9eee
  5c9833:	test   eax,eax
  5c9835:	je     0x5c989a
  5c9837:	mov    rax,QWORD PTR [rbp-0x708]
  5c983e:	mov    rdi,rax
  5c9841:	call   0x4b9eee
  5c9846:	test   eax,eax
  5c9848:	je     0x5c989a
  5c984a:	mov    rax,QWORD PTR [rbp-0x720]
  5c9851:	movzx  edx,WORD PTR [rax+0xd6]
  5c9858:	mov    rax,QWORD PTR [rbp-0x708]
  5c985f:	movzx  eax,WORD PTR [rax+0xd6]
  5c9866:	cmp    dx,ax
  5c9869:	jle    0x5c989a
  5c986b:	mov    rax,QWORD PTR [rbp-0x720]
  5c9872:	movzx  eax,WORD PTR [rax+0xd6]
  5c9879:	cmp    ax,0x4f
  5c987d:	jle    0x5c989a
  5c987f:	mov    rax,QWORD PTR [rbp-0x708]
  5c9886:	movzx  eax,WORD PTR [rax+0xd6]
  5c988d:	cmp    ax,0x4a
  5c9891:	jle    0x5c989a
  5c9893:	mov    eax,0x1
  5c9898:	jmp    0x5c989f
  5c989a:	mov    eax,0x0
  5c989f:	test   al,al
  5c98a1:	je     0x5c98fb
  5c98a3:	mov    rax,QWORD PTR [rbp-0x720]
  5c98aa:	movzx  eax,WORD PTR [rax+0xd6]
  5c98b1:	movsx  edx,ax
  5c98b4:	mov    rax,QWORD PTR [rbp-0x708]
  5c98bb:	movzx  eax,WORD PTR [rax+0xd6]
  5c98c2:	cwde
  5c98c3:	mov    ebx,edx
  5c98c5:	sub    ebx,eax
  5c98c7:	mov    eax,ebx
  5c98c9:	mov    DWORD PTR [rbp-0x1fc],eax
  5c98cf:	mov    edx,DWORD PTR [rbp-0x1fc]
  5c98d5:	mov    eax,edx
  5c98d7:	add    eax,eax
  5c98d9:	add    eax,edx
  5c98db:	mov    DWORD PTR [rbp-0x208],eax
  5c98e1:	add    DWORD PTR [rbp-0x208],0x7
  5c98e8:	cmp    DWORD PTR [rbp-0x208],0x19
  5c98ef:	jle    0x5c98fb
  5c98f1:	mov    DWORD PTR [rbp-0x208],0x19
  5c98fb:	mov    rax,QWORD PTR [rbp-0x720]
  5c9902:	mov    rdi,rax
  5c9905:	call   0x4b9eee
  5c990a:	test   eax,eax
  5c990c:	je     0x5c9928
  5c990e:	mov    rax,QWORD PTR [rbp-0x708]
  5c9915:	mov    rdi,rax
  5c9918:	call   0x4b9eee
  5c991d:	test   eax,eax
  5c991f:	je     0x5c9928
  5c9921:	mov    eax,0x1
  5c9926:	jmp    0x5c992d
  5c9928:	mov    eax,0x0
  5c992d:	test   al,al
  5c992f:	je     0x5c9971
  5c9931:	mov    rax,QWORD PTR [rbp-0x720]
  5c9938:	add    rax,0x1c0
  5c993e:	mov    esi,0x1d6
  5c9943:	mov    rdi,rax
  5c9946:	call   0x4d483a
  5c994b:	mov    DWORD PTR [rbp-0x200],eax
  5c9951:	mov    rax,QWORD PTR [rbp-0x720]
  5c9958:	add    rax,0x1c0
  5c995e:	mov    esi,0x1d7
  5c9963:	mov    rdi,rax
  5c9966:	call   0x4d483a
  5c996b:	mov    DWORD PTR [rbp-0x204],eax
  5c9971:	cmp    DWORD PTR [rbp-0x314],0x0
  5c9978:	jne    0x5c9a48
  5c997e:	mov    rax,QWORD PTR [rbp-0x708]
  5c9985:	add    rax,0x1c0
  5c998b:	mov    esi,0x1b
  5c9990:	mov    rdi,rax
  5c9993:	call   0x4d483a
  5c9998:	mov    ebx,eax
  5c999a:	mov    rax,QWORD PTR [rbp-0x720]
  5c99a1:	add    rax,0x1c0
  5c99a7:	mov    esi,0xd1
  5c99ac:	mov    rdi,rax
  5c99af:	call   0x4d483a
  5c99b4:	mov    edx,0x64
  5c99b9:	mov    ecx,edx
  5c99bb:	sub    ecx,eax
  5c99bd:	mov    eax,ecx
  5c99bf:	sub    eax,DWORD PTR [rbp-0x208]
  5c99c5:	sub    eax,DWORD PTR [rbp-0x200]
  5c99cb:	mov    ecx,ebx
  5c99cd:	imul   ecx,eax
  5c99d0:	mov    edx,0x51eb851f
  5c99d5:	mov    eax,ecx
  5c99d7:	imul   edx
  5c99d9:	sar    edx,0x5
  5c99dc:	mov    eax,ecx
  5c99de:	sar    eax,0x1f
  5c99e1:	mov    ecx,edx
  5c99e3:	sub    ecx,eax
  5c99e5:	mov    eax,ecx
  5c99e7:	mov    DWORD PTR [rbp-0x20c],eax
  5c99ed:	mov    rax,QWORD PTR [rbp-0x708]
  5c99f4:	add    rax,0x1c0
  5c99fa:	mov    esi,0x9e
  5c99ff:	mov    rdi,rax
  5c9a02:	call   0x4d483a
  5c9a07:	mov    edx,eax
  5c9a09:	imul   edx,DWORD PTR [rbp-0x274]
  5c9a10:	mov    eax,0x64
  5c9a15:	sub    eax,DWORD PTR [rbp-0x208]
  5c9a1b:	sub    eax,DWORD PTR [rbp-0x200]
  5c9a21:	mov    ecx,edx
  5c9a23:	imul   ecx,eax
  5c9a26:	mov    edx,0x68db8bad
  5c9a2b:	mov    eax,ecx
  5c9a2d:	imul   edx
  5c9a2f:	sar    edx,0xc
  5c9a32:	mov    eax,ecx
  5c9a34:	sar    eax,0x1f
  5c9a37:	mov    ecx,edx
  5c9a39:	sub    ecx,eax
  5c9a3b:	mov    eax,ecx
  5c9a3d:	add    DWORD PTR [rbp-0x20c],eax
  5c9a43:	jmp    0x5c9b26
  5c9a48:	cmp    DWORD PTR [rbp-0x314],0x1
  5c9a4f:	jne    0x5c9b1c
  5c9a55:	mov    rax,QWORD PTR [rbp-0x708]
  5c9a5c:	add    rax,0x1c0
  5c9a62:	mov    esi,0x1a
  5c9a67:	mov    rdi,rax
  5c9a6a:	call   0x4d483a
  5c9a6f:	mov    ebx,eax
  5c9a71:	mov    rax,QWORD PTR [rbp-0x720]
  5c9a78:	add    rax,0x1c0
  5c9a7e:	mov    esi,0xd1
  5c9a83:	mov    rdi,rax
  5c9a86:	call   0x4d483a
  5c9a8b:	mov    edx,0x64
  5c9a90:	mov    ecx,edx
  5c9a92:	sub    ecx,eax
  5c9a94:	mov    eax,ecx
  5c9a96:	sub    eax,DWORD PTR [rbp-0x208]
  5c9a9c:	sub    eax,DWORD PTR [rbp-0x204]
  5c9aa2:	mov    ecx,ebx
  5c9aa4:	imul   ecx,eax
  5c9aa7:	mov    edx,0x51eb851f
  5c9aac:	mov    eax,ecx
  5c9aae:	imul   edx
  5c9ab0:	sar    edx,0x5
  5c9ab3:	mov    eax,ecx
  5c9ab5:	sar    eax,0x1f
  5c9ab8:	mov    ecx,edx
  5c9aba:	sub    ecx,eax
  5c9abc:	mov    eax,ecx
  5c9abe:	mov    DWORD PTR [rbp-0x20c],eax
  5c9ac4:	mov    rax,QWORD PTR [rbp-0x708]
  5c9acb:	add    rax,0x1c0
  5c9ad1:	mov    esi,0x9d
  5c9ad6:	mov    rdi,rax
  5c9ad9:	call   0x4d483a
  5c9ade:	mov    edx,eax
  5c9ae0:	imul   edx,DWORD PTR [rbp-0x274]
  5c9ae7:	mov    eax,0x64
  5c9aec:	sub    eax,DWORD PTR [rbp-0x208]
  5c9af2:	sub    eax,DWORD PTR [rbp-0x204]
  5c9af8:	mov    ecx,edx
  5c9afa:	imul   ecx,eax
  5c9afd:	mov    edx,0x68db8bad
  5c9b02:	mov    eax,ecx
  5c9b04:	imul   edx
  5c9b06:	sar    edx,0xc
  5c9b09:	mov    eax,ecx
  5c9b0b:	sar    eax,0x1f
  5c9b0e:	mov    ecx,edx
  5c9b10:	sub    ecx,eax
  5c9b12:	mov    eax,ecx
  5c9b14:	add    DWORD PTR [rbp-0x20c],eax
  5c9b1a:	jmp    0x5c9b26
  5c9b1c:	mov    DWORD PTR [rbp-0x20c],0x0
  5c9b26:	mov    rax,QWORD PTR [rbp-0x708]
  5c9b2d:	mov    eax,DWORD PTR [rax+0x15c]
  5c9b33:	cmp    eax,0x5
  5c9b36:	jne    0x5c9bb3
  5c9b38:	mov    rax,QWORD PTR [rbp-0x720]
  5c9b3f:	mov    eax,DWORD PTR [rax+0x15c]
  5c9b45:	cmp    eax,0x5
  5c9b48:	jne    0x5c9bb3
  5c9b4a:	mov    eax,DWORD PTR [rbp-0x274]
  5c9b50:	imul   ecx,eax,0x55
  5c9b53:	mov    edx,0x51eb851f
  5c9b58:	mov    eax,ecx
  5c9b5a:	imul   edx
  5c9b5c:	sar    edx,0x5
  5c9b5f:	mov    eax,ecx
  5c9b61:	sar    eax,0x1f
  5c9b64:	mov    ecx,edx
  5c9b66:	sub    ecx,eax
  5c9b68:	mov    eax,ecx
  5c9b6a:	cmp    eax,DWORD PTR [rbp-0x20c]
  5c9b70:	jge    0x5c9b98
  5c9b72:	mov    eax,DWORD PTR [rbp-0x274]
  5c9b78:	imul   ecx,eax,0x55
  5c9b7b:	mov    edx,0x51eb851f
  5c9b80:	mov    eax,ecx
  5c9b82:	imul   edx
  5c9b84:	sar    edx,0x5
  5c9b87:	mov    eax,ecx
  5c9b89:	sar    eax,0x1f
  5c9b8c:	mov    ecx,edx
  5c9b8e:	sub    ecx,eax
  5c9b90:	mov    eax,ecx
  5c9b92:	mov    DWORD PTR [rbp-0x20c],eax
  5c9b98:	mov    eax,0x0
  5c9b9d:	cmp    DWORD PTR [rbp-0x20c],0x0
  5c9ba4:	cmovns eax,DWORD PTR [rbp-0x20c]
  5c9bab:	mov    DWORD PTR [rbp-0x20c],eax
  5c9bb1:	jmp    0x5c9bee
  5c9bb3:	mov    eax,0x0
  5c9bb8:	cmp    DWORD PTR [rbp-0x20c],0x0
  5c9bbf:	cmovns eax,DWORD PTR [rbp-0x20c]
  5c9bc6:	mov    DWORD PTR [rbp-0x20c],eax
  5c9bcc:	mov    eax,DWORD PTR [rbp-0x20c]
  5c9bd2:	cmp    eax,DWORD PTR [rbp-0x274]
  5c9bd8:	jge    0x5c9be2
  5c9bda:	mov    eax,DWORD PTR [rbp-0x20c]
  5c9be0:	jmp    0x5c9be8
  5c9be2:	mov    eax,DWORD PTR [rbp-0x274]
  5c9be8:	mov    DWORD PTR [rbp-0x20c],eax
  5c9bee:	mov    eax,DWORD PTR [rbp-0x20c]
  5c9bf4:	mov    edx,DWORD PTR [rbp-0x274]
  5c9bfa:	mov    ebx,edx
  5c9bfc:	sub    ebx,eax
  5c9bfe:	mov    eax,ebx
  5c9c00:	cdqe
  5c9c02:	mov    QWORD PTR [rbp-0x270],rax
  5c9c09:	cmp    DWORD PTR [rbp-0x314],0x0
  5c9c10:	jne    0x5c9c22
  5c9c12:	mov    rax,QWORD PTR [rbp-0x708]
  5c9c19:	mov    BYTE PTR [rax+0x1250],0x0
  5c9c20:	jmp    0x5c9c5c
  5c9c22:	cmp    DWORD PTR [rbp-0x314],0x1
  5c9c29:	jne    0x5c9c3b
  5c9c2b:	mov    rax,QWORD PTR [rbp-0x708]
  5c9c32:	mov    BYTE PTR [rax+0x1250],0x1
  5c9c39:	jmp    0x5c9c5c
  5c9c3b:	mov    edi,0x32
  5c9c40:	call   0x4d4a00
  5c9c45:	test   eax,eax
  5c9c47:	setne  al
  5c9c4a:	test   al,al
  5c9c4c:	je     0x5c9c5c
  5c9c4e:	mov    rax,QWORD PTR [rbp-0x708]
  5c9c55:	mov    BYTE PTR [rax+0x1250],0x1
  5c9c5c:	cmp    DWORD PTR [rbp-0x314],0x0
  5c9c63:	je     0x5c9c72
  5c9c65:	cmp    DWORD PTR [rbp-0x314],0x1
  5c9c6c:	jne    0x5c9fad
  5c9c72:	mov    rax,QWORD PTR [rbp-0x708]
  5c9c79:	add    rax,0x1c0
  5c9c7f:	mov    esi,0xef
  5c9c84:	mov    rdi,rax
  5c9c87:	call   0x4d483a
  5c9c8c:	mov    DWORD PTR [rbp-0x1f8],eax
  5c9c92:	cmp    DWORD PTR [rbp-0x1f8],0x0
  5c9c99:	je     0x5c9cb5
  5c9c9b:	cmp    DWORD PTR [rbp-0x1f8],0x0
  5c9ca2:	jle    0x5c9d19
  5c9ca4:	mov    eax,DWORD PTR [rbp-0x1f8]
  5c9caa:	mov    edi,eax
  5c9cac:	call   0x4d4a00
  5c9cb1:	test   eax,eax
  5c9cb3:	je     0x5c9d19
  5c9cb5:	mov    rax,QWORD PTR [rbp-0x718]
  5c9cbc:	mov    rax,QWORD PTR [rax]
  5c9cbf:	add    rax,0x10
  5c9cc3:	mov    rax,QWORD PTR [rax]
  5c9cc6:	mov    rdx,QWORD PTR [rbp-0x718]
  5c9ccd:	mov    esi,0x6
  5c9cd2:	mov    rdi,rdx
  5c9cd5:	call   rax
  5c9cd7:	cmp    eax,0x7
  5c9cda:	jg     0x5c9d19
  5c9cdc:	mov    rax,QWORD PTR [rbp-0x718]
  5c9ce3:	mov    rax,QWORD PTR [rax]
  5c9ce6:	add    rax,0x20
  5c9cea:	mov    rax,QWORD PTR [rax]
  5c9ced:	mov    rdx,QWORD PTR [rbp-0x708]
  5c9cf4:	mov    rbx,QWORD PTR [rbp-0x718]
  5c9cfb:	mov    rcx,rdx
  5c9cfe:	mov    edx,DWORD PTR [rbp+0x10]
  5c9d01:	mov    esi,0x3
  5c9d06:	mov    rdi,rbx
  5c9d09:	call   rax
  5c9d0b:	cmp    eax,0x7cf
  5c9d10:	jg     0x5c9d19
  5c9d12:	mov    eax,0x1
  5c9d17:	jmp    0x5c9d1e
  5c9d19:	mov    eax,0x0
  5c9d1e:	test   al,al
  5c9d20:	je     0x5c9fad
  5c9d26:	cmp    DWORD PTR [rbp-0x314],0x0
  5c9d2d:	jne    0x5c9d4b
  5c9d2f:	mov    rax,QWORD PTR [rbp-0x708]
  5c9d36:	add    rax,0x1c0
  5c9d3c:	mov    esi,0x48
  5c9d41:	mov    rdi,rax
  5c9d44:	call   0x4d483a
  5c9d49:	jmp    0x5c9d65
  5c9d4b:	mov    rax,QWORD PTR [rbp-0x708]
  5c9d52:	add    rax,0x1c0
  5c9d58:	mov    esi,0x47
  5c9d5d:	mov    rdi,rax
  5c9d60:	call   0x4d483a
  5c9d65:	mov    DWORD PTR [rbp-0x1f4],eax
  5c9d6b:	cmp    DWORD PTR [rbp-0x1f4],0x0
  5c9d72:	jns    0x5c9d7e
  5c9d74:	mov    DWORD PTR [rbp-0x1f4],0x0
  5c9d7e:	cmp    DWORD PTR [rbp-0x314],0x0
  5c9d85:	jne    0x5c9da3
  5c9d87:	mov    rax,QWORD PTR [rbp-0x708]
  5c9d8e:	add    rax,0x1c0
  5c9d94:	mov    esi,0x46
  5c9d99:	mov    rdi,rax
  5c9d9c:	call   0x4d483a
  5c9da1:	jmp    0x5c9dbd
  5c9da3:	mov    rax,QWORD PTR [rbp-0x708]
  5c9daa:	add    rax,0x1c0
  5c9db0:	mov    esi,0x45
  5c9db5:	mov    rdi,rax
  5c9db8:	call   0x4d483a
  5c9dbd:	mov    DWORD PTR [rbp-0x1f0],eax
  5c9dc3:	cmp    DWORD PTR [rbp-0x1f0],0x0
  5c9dca:	jns    0x5c9dd6
  5c9dcc:	mov    DWORD PTR [rbp-0x1f0],0x0
  5c9dd6:	mov    eax,DWORD PTR [rbp-0x274]
  5c9ddc:	mov    ecx,eax
  5c9dde:	imul   ecx,DWORD PTR [rbp-0x1f0]
  5c9de5:	mov    edx,0x51eb851f
  5c9dea:	mov    eax,ecx
  5c9dec:	imul   edx
  5c9dee:	sar    edx,0x5
  5c9df1:	mov    eax,ecx
  5c9df3:	sar    eax,0x1f
  5c9df6:	mov    ecx,edx
  5c9df8:	sub    ecx,eax
  5c9dfa:	mov    eax,ecx
  5c9dfc:	add    eax,DWORD PTR [rbp-0x1f4]
  5c9e02:	mov    DWORD PTR [rbp-0x1ec],eax
  5c9e08:	cmp    DWORD PTR [rbp-0x1ec],0x0
  5c9e0f:	jne    0x5c9e24
  5c9e11:	cmp    DWORD PTR [rbp-0x1f0],0x0
  5c9e18:	jle    0x5c9e24
  5c9e1a:	mov    DWORD PTR [rbp-0x1ec],0x1
  5c9e24:	cmp    DWORD PTR [rbp-0x1ec],0x1
  5c9e2b:	jle    0x5c9fad
  5c9e31:	cmp    DWORD PTR [rbp-0x314],0x0
  5c9e38:	jne    0x5c9ea8
  5c9e3a:	mov    rax,QWORD PTR [rbp-0x720]
  5c9e41:	add    rax,0x1c0
  5c9e47:	mov    esi,0x9e
  5c9e4c:	mov    rdi,rax
  5c9e4f:	call   0x4d483a
  5c9e54:	mov    edx,0x64
  5c9e59:	mov    ebx,edx
  5c9e5b:	sub    ebx,eax
  5c9e5d:	mov    eax,ebx
  5c9e5f:	mov    ecx,eax
  5c9e61:	imul   ecx,DWORD PTR [rbp-0x1ec]
  5c9e68:	mov    edx,0x51eb851f
  5c9e6d:	mov    eax,ecx
  5c9e6f:	imul   edx
  5c9e71:	sar    edx,0x5
  5c9e74:	mov    eax,ecx
  5c9e76:	sar    eax,0x1f
  5c9e79:	mov    ebx,edx
  5c9e7b:	sub    ebx,eax
  5c9e7d:	mov    rax,QWORD PTR [rbp-0x720]
  5c9e84:	add    rax,0x1c0
  5c9e8a:	mov    esi,0x1b
  5c9e8f:	mov    rdi,rax
  5c9e92:	call   0x4d483a
  5c9e97:	mov    edx,ebx
  5c9e99:	sub    edx,eax
  5c9e9b:	mov    eax,edx
  5c9e9d:	cdqe
  5c9e9f:	mov    QWORD PTR [rbp-0x268],rax
  5c9ea6:	jmp    0x5c9f14
  5c9ea8:	mov    rax,QWORD PTR [rbp-0x720]
  5c9eaf:	add    rax,0x1c0
  5c9eb5:	mov    esi,0x9d
  5c9eba:	mov    rdi,rax
  5c9ebd:	call   0x4d483a
  5c9ec2:	mov    edx,0x64
  5c9ec7:	mov    ecx,edx
  5c9ec9:	sub    ecx,eax
  5c9ecb:	mov    eax,ecx
  5c9ecd:	mov    ecx,eax
  5c9ecf:	imul   ecx,DWORD PTR [rbp-0x1ec]
  5c9ed6:	mov    edx,0x51eb851f
  5c9edb:	mov    eax,ecx
  5c9edd:	imul   edx
  5c9edf:	sar    edx,0x5
  5c9ee2:	mov    eax,ecx
  5c9ee4:	sar    eax,0x1f
  5c9ee7:	mov    ebx,edx
  5c9ee9:	sub    ebx,eax
  5c9eeb:	mov    rax,QWORD PTR [rbp-0x720]
  5c9ef2:	add    rax,0x1c0
  5c9ef8:	mov    esi,0x1a
  5c9efd:	mov    rdi,rax
  5c9f00:	call   0x4d483a
  5c9f05:	mov    edx,ebx
  5c9f07:	sub    edx,eax
  5c9f09:	mov    eax,edx
  5c9f0b:	cdqe
  5c9f0d:	mov    QWORD PTR [rbp-0x268],rax
  5c9f14:	cmp    QWORD PTR [rbp-0x268],0x0
  5c9f1c:	jg     0x5c9f29
  5c9f1e:	mov    QWORD PTR [rbp-0x268],0x1
  5c9f29:	mov    rax,QWORD PTR [rbp-0x708]
  5c9f30:	mov    eax,DWORD PTR [rax+0x15c]
  5c9f36:	cmp    eax,0x5
  5c9f39:	jne    0x5c9fad
  5c9f3b:	mov    rax,QWORD PTR [rbp-0x720]
  5c9f42:	mov    eax,DWORD PTR [rax+0x15c]
  5c9f48:	cmp    eax,0x5
  5c9f4b:	jne    0x5c9fad
  5c9f4d:	mov    edx,DWORD PTR [rbp-0x1ec]
  5c9f53:	mov    eax,edx
  5c9f55:	shl    eax,0x4
  5c9f58:	mov    ecx,eax
  5c9f5a:	sub    ecx,edx
  5c9f5c:	mov    edx,0x51eb851f
  5c9f61:	mov    eax,ecx
  5c9f63:	imul   edx
  5c9f65:	sar    edx,0x5
  5c9f68:	mov    eax,ecx
  5c9f6a:	sar    eax,0x1f
  5c9f6d:	mov    ecx,edx
  5c9f6f:	sub    ecx,eax
  5c9f71:	mov    eax,ecx
  5c9f73:	cdqe
  5c9f75:	cmp    rax,QWORD PTR [rbp-0x268]
  5c9f7c:	jle    0x5c9fad
  5c9f7e:	mov    edx,DWORD PTR [rbp-0x1ec]
  5c9f84:	mov    eax,edx
  5c9f86:	shl    eax,0x4
  5c9f89:	mov    ecx,eax
  5c9f8b:	sub    ecx,edx
  5c9f8d:	mov    edx,0x51eb851f
  5c9f92:	mov    eax,ecx
  5c9f94:	imul   edx
  5c9f96:	sar    edx,0x5
  5c9f99:	mov    eax,ecx
  5c9f9b:	sar    eax,0x1f
  5c9f9e:	mov    ecx,edx
  5c9fa0:	sub    ecx,eax
  5c9fa2:	mov    eax,ecx
  5c9fa4:	cdqe
  5c9fa6:	mov    QWORD PTR [rbp-0x268],rax
  5c9fad:	cmp    DWORD PTR [rbp-0x314],0x2
  5c9fb4:	je     0x5ca007
  5c9fb6:	mov    rax,QWORD PTR [rbp-0x720]
  5c9fbd:	add    rax,0x1c0
  5c9fc3:	mov    esi,0xda
  5c9fc8:	mov    rdi,rax
  5c9fcb:	call   0x4d483a
  5c9fd0:	mov    edi,eax
  5c9fd2:	call   0x4d4a00
  5c9fd7:	test   eax,eax
  5c9fd9:	je     0x5ca007
  5c9fdb:	mov    rax,QWORD PTR [rbp-0x708]
  5c9fe2:	add    rax,0x1c0
  5c9fe8:	mov    esi,0x8c
  5c9fed:	mov    rdi,rax
  5c9ff0:	call   0x4d483a
  5c9ff5:	mov    edi,eax
  5c9ff7:	call   0x4d4a00
  5c9ffc:	test   eax,eax
  5c9ffe:	jne    0x5ca007
  5ca000:	mov    eax,0x1
  5ca005:	jmp    0x5ca00c
  5ca007:	mov    eax,0x0
  5ca00c:	test   al,al
  5ca00e:	je     0x5ca01f
  5ca010:	mov    eax,DWORD PTR [rbp-0x274]
  5ca016:	cdqe
  5ca018:	mov    QWORD PTR [rbp-0x270],rax
  5ca01f:	cmp    QWORD PTR [rbp-0x270],0x0
  5ca027:	jns    0x5ca034
  5ca029:	mov    QWORD PTR [rbp-0x270],0x1
  5ca034:	cmp    QWORD PTR [rbp-0x268],0x1
  5ca03c:	jle    0x5ca0a6
  5ca03e:	cmp    DWORD PTR [rbp-0x328],0x0
  5ca045:	je     0x5ca0a6
  5ca047:	mov    eax,0x64
  5ca04c:	sub    eax,DWORD PTR [rbp-0x328]
  5ca052:	cdqe
  5ca054:	mov    rcx,rax
  5ca057:	imul   rcx,QWORD PTR [rbp-0x268]
  5ca05f:	movabs rdx,0xa3d70a3d70a3d70b
  5ca069:	mov    rax,rcx
  5ca06c:	imul   rdx
  5ca06f:	lea    rax,[rdx+rcx*1]
  5ca073:	mov    rdx,rax
  5ca076:	sar    rdx,0x6
  5ca07a:	mov    rax,rcx
  5ca07d:	sar    rax,0x3f
  5ca081:	mov    rcx,rdx
  5ca084:	sub    rcx,rax
  5ca087:	mov    rax,rcx
  5ca08a:	mov    QWORD PTR [rbp-0x268],rax
  5ca091:	cmp    QWORD PTR [rbp-0x268],0x0
  5ca099:	jg     0x5ca0a6
  5ca09b:	mov    QWORD PTR [rbp-0x268],0x1
  5ca0a6:	mov    rax,QWORD PTR [rbp-0x268]
  5ca0ad:	mov    DWORD PTR [rbp-0x310],eax
  5ca0b3:	cmp    DWORD PTR [rbp-0x30c],0xb
  5ca0ba:	je     0x5ca10c
  5ca0bc:	mov    rax,QWORD PTR [rbp-0x720]
  5ca0c3:	movzx  eax,WORD PTR [rax+0xd6]
  5ca0ca:	movsx  ebx,ax
  5ca0cd:	mov    rax,QWORD PTR [rbp-0x720]
  5ca0d4:	add    rax,0x1c0
  5ca0da:	mov    esi,0xb1
  5ca0df:	mov    rdi,rax
  5ca0e2:	call   0x4d483a
  5ca0e7:	mov    ecx,ebx
  5ca0e9:	imul   ecx,eax
  5ca0ec:	mov    edx,0x51eb851f
  5ca0f1:	mov    eax,ecx
  5ca0f3:	imul   edx
  5ca0f5:	sar    edx,0x5
  5ca0f8:	mov    eax,ecx
  5ca0fa:	sar    eax,0x1f
  5ca0fd:	mov    ecx,edx
  5ca0ff:	sub    ecx,eax
  5ca101:	mov    eax,ecx
  5ca103:	cdqe
  5ca105:	add    QWORD PTR [rbp-0x270],rax
  5ca10c:	mov    rax,QWORD PTR [rbp-0x708]
  5ca113:	add    rax,0x1c0
  5ca119:	mov    esi,0xaa
  5ca11e:	mov    rdi,rax
  5ca121:	call   0x4d483a
  5ca126:	test   eax,eax
  5ca128:	setg   al
  5ca12b:	test   al,al
  5ca12d:	je     0x5ca1b3
  5ca133:	mov    rax,QWORD PTR [rbp-0x708]
  5ca13a:	add    rax,0x1c0
  5ca140:	mov    esi,0x43
  5ca145:	mov    rdi,rax
  5ca148:	call   0x4d483a
  5ca14d:	add    eax,0x64
  5ca150:	cdqe
  5ca152:	mov    rcx,rax
  5ca155:	imul   rcx,QWORD PTR [rbp-0x270]
  5ca15d:	movabs rdx,0xa3d70a3d70a3d70b
  5ca167:	mov    rax,rcx
  5ca16a:	imul   rdx
  5ca16d:	lea    rax,[rdx+rcx*1]
  5ca171:	mov    rdx,rax
  5ca174:	sar    rdx,0x6
  5ca178:	mov    rax,rcx
  5ca17b:	sar    rax,0x3f
  5ca17f:	mov    rcx,rdx
  5ca182:	sub    rcx,rax
  5ca185:	mov    rax,rcx
  5ca188:	mov    QWORD PTR [rbp-0x270],rax
  5ca18f:	mov    rax,QWORD PTR [rbp-0x708]
  5ca196:	add    rax,0x1c0
  5ca19c:	mov    ecx,0x1
  5ca1a1:	mov    edx,0xffffffff
  5ca1a6:	mov    esi,0xaa
  5ca1ab:	mov    rdi,rax
  5ca1ae:	call   0x60abe0
  5ca1b3:	mov    rax,QWORD PTR [rbp-0x708]
  5ca1ba:	add    rax,0x1c0
  5ca1c0:	mov    esi,0x1dd
  5ca1c5:	mov    rdi,rax
  5ca1c8:	call   0x4d483a
  5ca1cd:	test   eax,eax
  5ca1cf:	setg   al
  5ca1d2:	test   al,al
  5ca1d4:	je     0x5ca23a
  5ca1d6:	mov    rax,QWORD PTR [rbp-0x708]
  5ca1dd:	add    rax,0x1c0
  5ca1e3:	mov    esi,0x1dd
  5ca1e8:	mov    rdi,rax
  5ca1eb:	call   0x4d483a
  5ca1f0:	mov    edx,0x64
  5ca1f5:	mov    ebx,edx
  5ca1f7:	sub    ebx,eax
  5ca1f9:	mov    eax,ebx
  5ca1fb:	cdqe
  5ca1fd:	mov    rcx,rax
  5ca200:	imul   rcx,QWORD PTR [rbp-0x270]
  5ca208:	movabs rdx,0xa3d70a3d70a3d70b
  5ca212:	mov    rax,rcx
  5ca215:	imul   rdx
  5ca218:	lea    rax,[rdx+rcx*1]
  5ca21c:	mov    rdx,rax
  5ca21f:	sar    rdx,0x6
  5ca223:	mov    rax,rcx
  5ca226:	sar    rax,0x3f
  5ca22a:	mov    rcx,rdx
  5ca22d:	sub    rcx,rax
  5ca230:	mov    rax,rcx
  5ca233:	mov    QWORD PTR [rbp-0x270],rax
  5ca23a:	mov    rax,QWORD PTR [rbp-0x708]
  5ca241:	add    rax,0x1c0
  5ca247:	mov    esi,0xa9
  5ca24c:	mov    rdi,rax
  5ca24f:	call   0x4d483a
  5ca254:	test   eax,eax
  5ca256:	setg   al
  5ca259:	test   al,al
  5ca25b:	je     0x5ca2e9
  5ca261:	mov    rax,QWORD PTR [rbp-0x708]
  5ca268:	add    rax,0x1c0
  5ca26e:	mov    esi,0x42
  5ca273:	mov    rdi,rax
  5ca276:	call   0x4d483a
  5ca27b:	mov    edx,0x64
  5ca280:	mov    ebx,edx
  5ca282:	sub    ebx,eax
  5ca284:	mov    eax,ebx
  5ca286:	cdqe
  5ca288:	mov    rcx,rax
  5ca28b:	imul   rcx,QWORD PTR [rbp-0x270]
  5ca293:	movabs rdx,0xa3d70a3d70a3d70b
  5ca29d:	mov    rax,rcx
  5ca2a0:	imul   rdx
  5ca2a3:	lea    rax,[rdx+rcx*1]
  5ca2a7:	mov    rdx,rax
  5ca2aa:	sar    rdx,0x6
  5ca2ae:	mov    rax,rcx
  5ca2b1:	sar    rax,0x3f
  5ca2b5:	mov    rcx,rdx
  5ca2b8:	sub    rcx,rax
  5ca2bb:	mov    rax,rcx
  5ca2be:	mov    QWORD PTR [rbp-0x270],rax
  5ca2c5:	mov    rax,QWORD PTR [rbp-0x708]
  5ca2cc:	add    rax,0x1c0
  5ca2d2:	mov    ecx,0x1
  5ca2d7:	mov    edx,0xffffffff
  5ca2dc:	mov    esi,0xa9
  5ca2e1:	mov    rdi,rax
  5ca2e4:	call   0x60abe0
  5ca2e9:	cmp    DWORD PTR [rbp-0x30c],0xa
  5ca2f0:	je     0x5ca308
  5ca2f2:	cmp    DWORD PTR [rbp-0x30c],0xc
  5ca2f9:	je     0x5ca308
  5ca2fb:	cmp    DWORD PTR [rbp-0x30c],0xd
  5ca302:	jne    0x5ca5fe
  5ca308:	mov    rax,QWORD PTR [rbp-0x720]
  5ca30f:	add    rax,0x1c0
  5ca315:	mov    esi,0x191
  5ca31a:	mov    rdi,rax
  5ca31d:	call   0x4d483a
  5ca322:	mov    ebx,eax
  5ca324:	mov    rax,QWORD PTR [rbp-0x708]
  5ca32b:	add    rax,0x1c0
  5ca331:	mov    esi,0x192
  5ca336:	mov    rdi,rax
  5ca339:	call   0x4d483a
  5ca33e:	mov    edx,ebx
  5ca340:	sub    edx,eax
  5ca342:	mov    eax,edx
  5ca344:	mov    DWORD PTR [rbp-0x1e8],eax
  5ca34a:	mov    rax,QWORD PTR [rbp-0x720]
  5ca351:	add    rax,0x1c0
  5ca357:	mov    esi,0x193
  5ca35c:	mov    rdi,rax
  5ca35f:	call   0x4d483a
  5ca364:	mov    ebx,eax
  5ca366:	mov    rax,QWORD PTR [rbp-0x708]
  5ca36d:	add    rax,0x1c0
  5ca373:	mov    esi,0x194
  5ca378:	mov    rdi,rax
  5ca37b:	call   0x4d483a
  5ca380:	mov    ecx,ebx
  5ca382:	sub    ecx,eax
  5ca384:	mov    eax,ecx
  5ca386:	mov    DWORD PTR [rbp-0x1e4],eax
  5ca38c:	mov    rax,QWORD PTR [rbp-0x720]
  5ca393:	add    rax,0x1c0
  5ca399:	mov    esi,0x195
  5ca39e:	mov    rdi,rax
  5ca3a1:	call   0x4d483a
  5ca3a6:	mov    ebx,eax
  5ca3a8:	mov    rax,QWORD PTR [rbp-0x708]
  5ca3af:	add    rax,0x1c0
  5ca3b5:	mov    esi,0x196
  5ca3ba:	mov    rdi,rax
  5ca3bd:	call   0x4d483a
  5ca3c2:	mov    edx,ebx
  5ca3c4:	sub    edx,eax
  5ca3c6:	mov    eax,edx
  5ca3c8:	mov    DWORD PTR [rbp-0x1e0],eax
  5ca3ce:	mov    rax,QWORD PTR [rbp-0x720]
  5ca3d5:	add    rax,0x1c0
  5ca3db:	mov    esi,0x197
  5ca3e0:	mov    rdi,rax
  5ca3e3:	call   0x4d483a
  5ca3e8:	mov    ebx,eax
  5ca3ea:	mov    rax,QWORD PTR [rbp-0x708]
  5ca3f1:	add    rax,0x1c0
  5ca3f7:	mov    esi,0x198
  5ca3fc:	mov    rdi,rax
  5ca3ff:	call   0x4d483a
  5ca404:	mov    ecx,ebx
  5ca406:	sub    ecx,eax
  5ca408:	mov    eax,ecx
  5ca40a:	mov    DWORD PTR [rbp-0x1dc],eax
  5ca410:	mov    rax,QWORD PTR [rbp-0x720]
  5ca417:	add    rax,0x1c0
  5ca41d:	mov    esi,0x199
  5ca422:	mov    rdi,rax
  5ca425:	call   0x4d483a
  5ca42a:	mov    ebx,eax
  5ca42c:	mov    rax,QWORD PTR [rbp-0x708]
  5ca433:	add    rax,0x1c0
  5ca439:	mov    esi,0x19a
  5ca43e:	mov    rdi,rax
  5ca441:	call   0x4d483a
  5ca446:	mov    edx,ebx
  5ca448:	sub    edx,eax
  5ca44a:	mov    eax,edx
  5ca44c:	mov    DWORD PTR [rbp-0x1d8],eax
  5ca452:	mov    eax,0x0
  5ca457:	cmp    DWORD PTR [rbp-0x1e8],0x0
  5ca45e:	cmovns eax,DWORD PTR [rbp-0x1e8]
  5ca465:	mov    DWORD PTR [rbp-0x1e8],eax
  5ca46b:	mov    eax,0x0
  5ca470:	cmp    DWORD PTR [rbp-0x1e4],0x0
  5ca477:	cmovns eax,DWORD PTR [rbp-0x1e4]
  5ca47e:	mov    DWORD PTR [rbp-0x1e4],eax
  5ca484:	mov    eax,0x0
  5ca489:	cmp    DWORD PTR [rbp-0x1e0],0x0
  5ca490:	cmovns eax,DWORD PTR [rbp-0x1e0]
  5ca497:	mov    DWORD PTR [rbp-0x1e0],eax
  5ca49d:	mov    eax,0x0
  5ca4a2:	cmp    DWORD PTR [rbp-0x1dc],0x0
  5ca4a9:	cmovns eax,DWORD PTR [rbp-0x1dc]
  5ca4b0:	mov    DWORD PTR [rbp-0x1dc],eax
  5ca4b6:	mov    eax,0x0
  5ca4bb:	cmp    DWORD PTR [rbp-0x1d8],0x0
  5ca4c2:	cmovns eax,DWORD PTR [rbp-0x1d8]
  5ca4c9:	mov    DWORD PTR [rbp-0x1d8],eax
  5ca4cf:	mov    eax,DWORD PTR [rbp-0x1e4]
  5ca4d5:	mov    edx,DWORD PTR [rbp-0x1e8]
  5ca4db:	lea    eax,[rdx+rax*1]
  5ca4de:	add    eax,DWORD PTR [rbp-0x1e0]
  5ca4e4:	add    eax,DWORD PTR [rbp-0x1dc]
  5ca4ea:	add    eax,DWORD PTR [rbp-0x1d8]
  5ca4f0:	mov    DWORD PTR [rbp-0x1d4],eax
  5ca4f6:	mov    rax,QWORD PTR [rbp-0x708]
  5ca4fd:	mov    eax,DWORD PTR [rax+0x15c]
  5ca503:	cmp    eax,0x5
  5ca506:	jne    0x5ca58f
  5ca50c:	mov    rax,QWORD PTR [rbp-0x720]
  5ca513:	mov    eax,DWORD PTR [rax+0x15c]
  5ca519:	cmp    eax,0x5
  5ca51c:	jne    0x5ca58f
  5ca51e:	mov    eax,DWORD PTR [rbp-0x1d4]
  5ca524:	imul   eax,eax,0x12c
  5ca52a:	mov    edx,DWORD PTR [rbp-0x1d4]
  5ca530:	add    edx,0x64
  5ca533:	mov    DWORD PTR [rbp-0x750],edx
  5ca539:	mov    edx,eax
  5ca53b:	sar    edx,0x1f
  5ca53e:	idiv   DWORD PTR [rbp-0x750]
  5ca544:	mov    DWORD PTR [rbp-0x1d4],eax
  5ca54a:	mov    eax,DWORD PTR [rbp-0x1d4]
  5ca550:	add    eax,0x3e8
  5ca555:	cdqe
  5ca557:	mov    rcx,rax
  5ca55a:	imul   rcx,QWORD PTR [rbp-0x270]
  5ca562:	movabs rdx,0x20c49ba5e353f7cf
  5ca56c:	mov    rax,rcx
  5ca56f:	imul   rdx
  5ca572:	sar    rdx,0x7
  5ca576:	mov    rax,rcx
  5ca579:	sar    rax,0x3f
  5ca57d:	mov    rcx,rdx
  5ca580:	sub    rcx,rax
  5ca583:	mov    rax,rcx
  5ca586:	mov    QWORD PTR [rbp-0x270],rax
  5ca58d:	jmp    0x5ca5fe
  5ca58f:	mov    eax,DWORD PTR [rbp-0x1d4]
  5ca595:	imul   eax,eax,0x7d0
  5ca59b:	mov    edx,DWORD PTR [rbp-0x1d4]
  5ca5a1:	add    edx,0x64
  5ca5a4:	mov    DWORD PTR [rbp-0x750],edx
  5ca5aa:	mov    edx,eax
  5ca5ac:	sar    edx,0x1f
  5ca5af:	idiv   DWORD PTR [rbp-0x750]
  5ca5b5:	mov    DWORD PTR [rbp-0x1d4],eax
  5ca5bb:	mov    eax,DWORD PTR [rbp-0x1d4]
  5ca5c1:	add    eax,0x3e8
  5ca5c6:	cdqe
  5ca5c8:	mov    rcx,rax
  5ca5cb:	imul   rcx,QWORD PTR [rbp-0x270]
  5ca5d3:	movabs rdx,0x20c49ba5e353f7cf
  5ca5dd:	mov    rax,rcx
  5ca5e0:	imul   rdx
  5ca5e3:	sar    rdx,0x7
  5ca5e7:	mov    rax,rcx
  5ca5ea:	sar    rax,0x3f
  5ca5ee:	mov    rcx,rdx
  5ca5f1:	sub    rcx,rax
  5ca5f4:	mov    rax,rcx
  5ca5f7:	mov    QWORD PTR [rbp-0x270],rax
  5ca5fe:	mov    DWORD PTR [rbp-0x260],0x0
  5ca608:	mov    DWORD PTR [rbp-0x25c],0x0
  5ca612:	cmp    DWORD PTR [rbp-0x30c],0xb
  5ca619:	je     0x5ca65b
  5ca61b:	mov    rax,QWORD PTR [rbp-0x720]
  5ca622:	add    rax,0x1c0
  5ca628:	mov    esi,0xe2
  5ca62d:	mov    rdi,rax
  5ca630:	call   0x4d483a
  5ca635:	mov    DWORD PTR [rbp-0x260],eax
  5ca63b:	mov    rax,QWORD PTR [rbp-0x720]
  5ca642:	add    rax,0x1c0
  5ca648:	mov    esi,0x90
  5ca64d:	mov    rdi,rax
  5ca650:	call   0x4d483a
  5ca655:	mov    DWORD PTR [rbp-0x25c],eax
  5ca65b:	cmp    DWORD PTR [rbp-0x260],0x0
  5ca662:	jne    0x5ca671
  5ca664:	cmp    DWORD PTR [rbp-0x25c],0x0
  5ca66b:	je     0x5ca7e6
  5ca671:	mov    rax,QWORD PTR [rbp-0x720]
  5ca678:	mov    rdi,rax
  5ca67b:	call   0x5ffb94
  5ca680:	mov    QWORD PTR [rbp-0x1d0],rax
  5ca687:	cmp    QWORD PTR [rbp-0x1d0],0x0
  5ca68f:	je     0x5ca7e6
  5ca695:	mov    rax,QWORD PTR [rbp-0x1d0]
  5ca69c:	add    rax,0x3a8
  5ca6a2:	mov    esi,0x2
  5ca6a7:	mov    rdi,rax
  5ca6aa:	call   0x76997c
  5ca6af:	mov    DWORD PTR [rbp-0x1c4],eax
  5ca6b5:	cmp    DWORD PTR [rbp-0x1c4],0x0
  5ca6bc:	jle    0x5ca7e6
  5ca6c2:	mov    rax,QWORD PTR [rip+0x18c3dff]        # 0x1e8e4c8
  5ca6c9:	mov    rax,QWORD PTR [rax+0x12a9f8]
  5ca6d0:	mov    edx,DWORD PTR [rbp-0x1c4]
  5ca6d6:	mov    esi,edx
  5ca6d8:	mov    rdi,rax
  5ca6db:	call   0x4f3e80
  5ca6e0:	mov    QWORD PTR [rbp-0x1c0],rax
  5ca6e7:	cmp    QWORD PTR [rbp-0x1c0],0x0
  5ca6ef:	je     0x5ca7e6
  5ca6f5:	mov    rax,QWORD PTR [rbp-0x1c0]
  5ca6fc:	mov    rdi,rax
  5ca6ff:	call   0x74cf86
  5ca704:	cmp    eax,0x1
  5ca707:	sete   al
  5ca70a:	test   al,al
  5ca70c:	je     0x5ca740
  5ca70e:	mov    eax,DWORD PTR [rbp-0x260]
  5ca714:	cdqe
  5ca716:	add    QWORD PTR [rbp-0x270],rax
  5ca71d:	mov    rax,QWORD PTR [rbp-0x708]
  5ca724:	add    rax,0x1c0
  5ca72a:	mov    esi,0xe1
  5ca72f:	mov    rdi,rax
  5ca732:	call   0x4d483a
  5ca737:	cdqe
  5ca739:	sub    QWORD PTR [rbp-0x270],rax
  5ca740:	mov    rax,QWORD PTR [rbp-0x720]
  5ca747:	add    rax,0x1c0
  5ca74d:	mov    esi,0x33
  5ca752:	mov    rdi,rax
  5ca755:	call   0x4d483a
  5ca75a:	mov    DWORD PTR [rbp-0x1b8],eax
  5ca760:	mov    rax,QWORD PTR [rbp-0x1c0]
  5ca767:	mov    rdi,rax
  5ca76a:	call   0x74cf86
  5ca76f:	mov    edx,DWORD PTR [rbp-0x1b8]
  5ca775:	mov    ebx,edx
  5ca777:	mov    ecx,eax
  5ca779:	sar    ebx,cl
  5ca77b:	mov    eax,ebx
  5ca77d:	and    eax,0x1
  5ca780:	test   al,al
  5ca782:	je     0x5ca7e6
  5ca784:	mov    rax,QWORD PTR [rbp-0x720]
  5ca78b:	add    rax,0x1c0
  5ca791:	mov    esi,0x91
  5ca796:	mov    rdi,rax
  5ca799:	call   0x4d483a
  5ca79e:	mov    DWORD PTR [rbp-0x1b4],eax
  5ca7a4:	cmp    DWORD PTR [rbp-0x1b4],0x0
  5ca7ab:	jne    0x5ca7b7
  5ca7ad:	mov    DWORD PTR [rbp-0x1b4],0x64
  5ca7b7:	mov    eax,DWORD PTR [rbp-0x25c]
  5ca7bd:	mov    ecx,eax
  5ca7bf:	imul   ecx,DWORD PTR [rbp-0x1b4]
  5ca7c6:	mov    edx,0x51eb851f
  5ca7cb:	mov    eax,ecx
  5ca7cd:	imul   edx
  5ca7cf:	sar    edx,0x5
  5ca7d2:	mov    eax,ecx
  5ca7d4:	sar    eax,0x1f
  5ca7d7:	mov    ecx,edx
  5ca7d9:	sub    ecx,eax
  5ca7db:	mov    eax,ecx
  5ca7dd:	cdqe
  5ca7df:	add    QWORD PTR [rbp-0x270],rax
  5ca7e6:	mov    rax,QWORD PTR [rbp-0x708]
  5ca7ed:	add    rax,0x1c0
  5ca7f3:	mov    esi,0xdf
  5ca7f8:	mov    rdi,rax
  5ca7fb:	call   0x4d483a
  5ca800:	mov    ebx,eax
  5ca802:	mov    rax,QWORD PTR [rbp-0x720]
  5ca809:	add    rax,0x1c0
  5ca80f:	mov    esi,0xe0
  5ca814:	mov    rdi,rax
  5ca817:	call   0x4d483a
  5ca81c:	mov    edx,ebx
  5ca81e:	sub    edx,eax
  5ca820:	mov    eax,edx
  5ca822:	mov    DWORD PTR [rbp-0x258],eax
  5ca828:	mov    eax,0x0
  5ca82d:	cmp    DWORD PTR [rbp-0x258],0x0
  5ca834:	cmovns eax,DWORD PTR [rbp-0x258]
  5ca83b:	mov    DWORD PTR [rbp-0x258],eax
  5ca841:	mov    eax,DWORD PTR [rbp-0x258]
  5ca847:	mov    edi,eax
  5ca849:	call   0x4d4a00
  5ca84e:	test   eax,eax
  5ca850:	setne  al
  5ca853:	test   al,al
  5ca855:	je     0x5ca873
  5ca857:	mov    rax,QWORD PTR [rbp-0x270]
  5ca85e:	mov    rdx,rax
  5ca861:	shr    rdx,0x3f
  5ca865:	lea    rax,[rdx+rax*1]
  5ca869:	sar    rax,1
  5ca86c:	mov    QWORD PTR [rbp-0x270],rax
  5ca873:	mov    rax,QWORD PTR [rbp-0x708]
  5ca87a:	add    rax,0x1c0
  5ca880:	mov    esi,0x18b
  5ca885:	mov    rdi,rax
  5ca888:	call   0x4d483a
  5ca88d:	mov    edi,eax
  5ca88f:	call   0x4d4a00
  5ca894:	test   eax,eax
  5ca896:	setne  al
  5ca899:	test   al,al
  5ca89b:	je     0x5ca8a4
  5ca89d:	shl    QWORD PTR [rbp-0x270],1
  5ca8a4:	cmp    QWORD PTR [rbp-0x270],0x0
  5ca8ac:	jle    0x5cb2f0
  5ca8b2:	cmp    DWORD PTR [rbp-0x30c],0xa
  5ca8b9:	je     0x5ca8d1
  5ca8bb:	cmp    DWORD PTR [rbp-0x30c],0xb
  5ca8c2:	je     0x5ca8d1
  5ca8c4:	cmp    DWORD PTR [rbp-0x30c],0x9
  5ca8cb:	jne    0x5cb2f0
  5ca8d1:	mov    rax,QWORD PTR [rbp-0x708]
  5ca8d8:	add    rax,0x1c0
  5ca8de:	mov    esi,0xb4
  5ca8e3:	mov    rdi,rax
  5ca8e6:	call   0x4d483a
  5ca8eb:	mov    DWORD PTR [rbp-0x1b0],eax
  5ca8f1:	mov    rax,QWORD PTR [rbp-0x708]
  5ca8f8:	add    rax,0x1c0
  5ca8fe:	mov    esi,0xb3
  5ca903:	mov    rdi,rax
  5ca906:	call   0x4d483a
  5ca90b:	mov    DWORD PTR [rbp-0x1ac],eax
  5ca911:	cmp    DWORD PTR [rbp-0x1ac],0x0
  5ca918:	jle    0x5caa7b
  5ca91e:	cmp    DWORD PTR [rbp-0x1b0],0x0
  5ca925:	jle    0x5caa7b
  5ca92b:	mov    rax,QWORD PTR [rbp-0x708]
  5ca932:	add    rax,0x1c0
  5ca938:	mov    esi,0x1e5
  5ca93d:	mov    rdi,rax
  5ca940:	call   0x4d483a
  5ca945:	cvtsi2sd xmm0,eax
  5ca949:	movsd  xmm1,QWORD PTR [rip+0xdc905f]        # 0x13939b0
  5ca951:	divsd  xmm0,xmm1
  5ca955:	movsd  xmm1,QWORD PTR [rip+0xdc905b]        # 0x13939b8
  5ca95d:	addsd  xmm0,xmm1
  5ca961:	unpcklpd xmm0,xmm0
  5ca965:	cvtpd2ps xmm0,xmm0
  5ca969:	movss  DWORD PTR [rbp-0x1a8],xmm0
  5ca971:	xorps  xmm0,xmm0
  5ca974:	ucomiss xmm0,DWORD PTR [rbp-0x1a8]
  5ca97b:	seta   al
  5ca97e:	test   al,al
  5ca980:	je     0x5ca98d
  5ca982:	mov    eax,0x0
  5ca987:	mov    DWORD PTR [rbp-0x1a8],eax
  5ca98d:	cvtsi2ss xmm0,DWORD PTR [rbp-0x1b0]
  5ca995:	mulss  xmm0,DWORD PTR [rbp-0x1a8]
  5ca99d:	cvttss2si eax,xmm0
  5ca9a1:	mov    DWORD PTR [rbp-0x1b0],eax
  5ca9a7:	mov    rax,QWORD PTR [rbp-0x708]
  5ca9ae:	add    rax,0x1c0
  5ca9b4:	mov    esi,0xf
  5ca9b9:	mov    rdi,rax
  5ca9bc:	call   0x4d483a
  5ca9c1:	mov    DWORD PTR [rbp-0x1a4],eax
  5ca9c7:	mov    eax,DWORD PTR [rbp-0x1b0]
  5ca9cd:	cdqe
  5ca9cf:	mov    rcx,rax
  5ca9d2:	imul   rcx,QWORD PTR [rbp-0x270]
  5ca9da:	mov    edx,DWORD PTR [rbp-0x1ac]
  5ca9e0:	mov    eax,edx
  5ca9e2:	shl    eax,0x2
  5ca9e5:	add    eax,edx
  5ca9e7:	add    eax,eax
  5ca9e9:	cdqe
  5ca9eb:	mov    QWORD PTR [rbp-0x750],rax
  5ca9f2:	mov    rdx,rcx
  5ca9f5:	mov    rax,rdx
  5ca9f8:	sar    rdx,0x3f
  5ca9fc:	idiv   QWORD PTR [rbp-0x750]
  5caa03:	mov    DWORD PTR [rbp-0x1a0],eax
  5caa09:	mov    eax,DWORD PTR [rbp-0x1a0]
  5caa0f:	cmp    eax,DWORD PTR [rbp-0x1a4]
  5caa15:	jle    0x5caa23
  5caa17:	mov    eax,DWORD PTR [rbp-0x1a4]
  5caa1d:	mov    DWORD PTR [rbp-0x1a0],eax
  5caa23:	mov    eax,DWORD PTR [rbp-0x1a0]
  5caa29:	mov    ecx,eax
  5caa2b:	imul   ecx,DWORD PTR [rbp-0x1ac]
  5caa32:	mov    edx,0x66666667
  5caa37:	mov    eax,ecx
  5caa39:	imul   edx
  5caa3b:	sar    edx,0x2
  5caa3e:	mov    eax,ecx
  5caa40:	sar    eax,0x1f
  5caa43:	mov    ecx,edx
  5caa45:	sub    ecx,eax
  5caa47:	mov    eax,ecx
  5caa49:	cdqe
  5caa4b:	sub    QWORD PTR [rbp-0x270],rax
  5caa52:	mov    eax,DWORD PTR [rbp-0x1a0]
  5caa58:	mov    edx,eax
  5caa5a:	neg    edx
  5caa5c:	mov    rax,QWORD PTR [rbp-0x708]
  5caa63:	add    rax,0x1c0
  5caa69:	mov    ecx,0x1
  5caa6e:	mov    esi,0xf
  5caa73:	mov    rdi,rax
  5caa76:	call   0x60abe0
  5caa7b:	cmp    QWORD PTR [rbp-0x340],0x0
  5caa83:	je     0x5cb1bb
  5caa89:	cmp    QWORD PTR [rbp-0x270],0x0
  5caa91:	jle    0x5caab4
  5caa93:	mov    rax,QWORD PTR [rbp-0x340]
  5caa9a:	add    rax,0x68c8
  5caaa0:	mov    rdi,rax
  5caaa3:	call   0x52cf82
  5caaa8:	test   rax,rax
  5caaab:	je     0x5caab4
  5caaad:	mov    eax,0x1
  5caab2:	jmp    0x5caab9
  5caab4:	mov    eax,0x0
  5caab9:	test   al,al
  5caabb:	je     0x5cae3c
  5caac1:	mov    rax,QWORD PTR [rbp-0x708]
  5caac8:	add    rax,0x1c0
  5caace:	mov    esi,0x16c
  5caad3:	mov    rdi,rax
  5caad6:	call   0x4d483a
  5caadb:	mov    DWORD PTR [rbp-0x19c],eax
  5caae1:	cmp    DWORD PTR [rbp-0x19c],0x0
  5caae8:	je     0x5cae3c
  5caaee:	mov    DWORD PTR [rbp-0x5f0],0x0
  5caaf8:	mov    DWORD PTR [rbp-0x5ec],0x0
  5cab02:	mov    DWORD PTR [rbp-0x5e8],0x0
  5cab0c:	mov    DWORD PTR [rbp-0x198],0x0
  5cab16:	jmp    0x5cab93
  5cab18:	mov    eax,DWORD PTR [rbp-0x198]
  5cab1e:	cdqe
  5cab20:	mov    rdx,QWORD PTR [rbp-0x340]
  5cab27:	add    rdx,0x68c8
  5cab2e:	mov    rsi,rax
  5cab31:	mov    rdi,rdx
  5cab34:	call   0x52cfbc
  5cab39:	mov    eax,DWORD PTR [rax+0x8]
  5cab3c:	mov    esi,eax
  5cab3e:	mov    rax,QWORD PTR [rip+0x18c2ddb]        # 0x1e8d920
  5cab45:	mov    rdi,rax
  5cab48:	call   0x5d716e
  5cab4d:	movsx  eax,al
  5cab50:	test   eax,eax
  5cab52:	je     0x5cab5b
  5cab54:	cmp    eax,0x1
  5cab57:	je     0x5cab6c
  5cab59:	jmp    0x5cab7d
  5cab5b:	mov    eax,DWORD PTR [rbp-0x5f0]
  5cab61:	add    eax,0x1
  5cab64:	mov    DWORD PTR [rbp-0x5f0],eax
  5cab6a:	jmp    0x5cab8c
  5cab6c:	mov    eax,DWORD PTR [rbp-0x5ec]
  5cab72:	add    eax,0x1
  5cab75:	mov    DWORD PTR [rbp-0x5ec],eax
  5cab7b:	jmp    0x5cab8c
  5cab7d:	mov    eax,DWORD PTR [rbp-0x5e8]
  5cab83:	add    eax,0x1
  5cab86:	mov    DWORD PTR [rbp-0x5e8],eax
  5cab8c:	add    DWORD PTR [rbp-0x198],0x1
  5cab93:	mov    rax,QWORD PTR [rbp-0x340]
  5cab9a:	add    rax,0x68c8
  5caba0:	mov    rdi,rax
  5caba3:	call   0x52cf82
  5caba8:	cmp    eax,DWORD PTR [rbp-0x198]
  5cabae:	setg   al
  5cabb1:	test   al,al
  5cabb3:	jne    0x5cab18
  5cabb9:	mov    DWORD PTR [rbp-0x194],0x2
  5cabc3:	mov    eax,DWORD PTR [rbp-0x5f0]
  5cabc9:	test   eax,eax
  5cabcb:	jle    0x5cabd9
  5cabcd:	mov    DWORD PTR [rbp-0x194],0x0
  5cabd7:	jmp    0x5cabf9
  5cabd9:	mov    eax,DWORD PTR [rbp-0x5ec]
  5cabdf:	test   eax,eax
  5cabe1:	jle    0x5cabef
  5cabe3:	mov    DWORD PTR [rbp-0x194],0x1
  5cabed:	jmp    0x5cabf9
  5cabef:	mov    DWORD PTR [rbp-0x194],0x2
  5cabf9:	mov    eax,DWORD PTR [rbp-0x19c]
  5cabff:	cdqe
  5cac01:	mov    rcx,rax
  5cac04:	imul   rcx,QWORD PTR [rbp-0x270]
  5cac0c:	movabs rdx,0xa3d70a3d70a3d70b
  5cac16:	mov    rax,rcx
  5cac19:	imul   rdx
  5cac1c:	lea    rax,[rdx+rcx*1]
  5cac20:	mov    rdx,rax
  5cac23:	sar    rdx,0x6
  5cac27:	mov    rax,rcx
  5cac2a:	sar    rax,0x3f
  5cac2e:	mov    rcx,rdx
  5cac31:	sub    rcx,rax
  5cac34:	mov    rax,rcx
  5cac37:	mov    DWORD PTR [rbp-0x190],eax
  5cac3d:	mov    DWORD PTR [rbp-0x198],0x0
  5cac47:	jmp    0x5cae16
  5cac4c:	mov    eax,DWORD PTR [rbp-0x198]
  5cac52:	cdqe
  5cac54:	mov    rdx,QWORD PTR [rbp-0x340]
  5cac5b:	add    rdx,0x68c8
  5cac62:	mov    rsi,rax
  5cac65:	mov    rdi,rdx
  5cac68:	call   0x52cfbc
  5cac6d:	mov    eax,DWORD PTR [rax+0x8]
  5cac70:	mov    esi,eax
  5cac72:	mov    rax,QWORD PTR [rip+0x18c2ca7]        # 0x1e8d920
  5cac79:	mov    rdi,rax
  5cac7c:	call   0x5d716e
  5cac81:	movsx  eax,al
  5cac84:	mov    DWORD PTR [rbp-0x18c],eax
  5cac8a:	cmp    DWORD PTR [rbp-0x18c],0x0
  5cac91:	jne    0x5cac9c
  5cac93:	cmp    DWORD PTR [rbp-0x194],0x0
  5cac9a:	je     0x5cacd5
  5cac9c:	cmp    DWORD PTR [rbp-0x18c],0x1
  5caca3:	jne    0x5cacae
  5caca5:	cmp    DWORD PTR [rbp-0x194],0x1
  5cacac:	je     0x5cacd5
  5cacae:	cmp    DWORD PTR [rbp-0x18c],0x0
  5cacb5:	je     0x5cae0f
  5cacbb:	cmp    DWORD PTR [rbp-0x18c],0x1
  5cacc2:	je     0x5cae0f
  5cacc8:	cmp    DWORD PTR [rbp-0x194],0x2
  5caccf:	jne    0x5cae0f
  5cacd5:	mov    eax,DWORD PTR [rbp-0x198]
  5cacdb:	cdqe
  5cacdd:	mov    rdx,QWORD PTR [rbp-0x340]
  5cace4:	add    rdx,0x68c8
  5caceb:	mov    rsi,rax
  5cacee:	mov    rdi,rdx
  5cacf1:	call   0x52cfbc
  5cacf6:	mov    edx,DWORD PTR [rax]
  5cacf8:	mov    rax,QWORD PTR [rip+0x18c37c9]        # 0x1e8e4c8
  5cacff:	mov    rax,QWORD PTR [rax+0x12a9e8]
  5cad06:	mov    esi,edx
  5cad08:	mov    rdi,rax
  5cad0b:	call   0x4bb42e
  5cad10:	mov    QWORD PTR [rbp-0x188],rax
  5cad17:	cmp    QWORD PTR [rbp-0x188],0x0
  5cad1f:	je     0x5cae0f
  5cad25:	mov    eax,DWORD PTR [rbp-0x194]
  5cad2b:	cdqe
  5cad2d:	mov    eax,DWORD PTR [rbp+rax*4-0x5f0]
  5cad34:	mov    DWORD PTR [rbp-0x744],eax
  5cad3a:	mov    eax,DWORD PTR [rbp-0x190]
  5cad40:	mov    edx,eax
  5cad42:	sar    edx,0x1f
  5cad45:	idiv   DWORD PTR [rbp-0x744]
  5cad4b:	mov    DWORD PTR [rbp-0x180],eax
  5cad51:	mov    eax,DWORD PTR [rbp-0x180]
  5cad57:	mov    edx,eax
  5cad59:	neg    edx
  5cad5b:	mov    rax,QWORD PTR [rbp-0x188]
  5cad62:	add    rax,0x1c0
  5cad68:	mov    ecx,0x1
  5cad6d:	mov    esi,0x2
  5cad72:	mov    rdi,rax
  5cad75:	call   0x60abe0
  5cad7a:	mov    eax,DWORD PTR [rbp-0x180]
  5cad80:	sub    DWORD PTR [rbp-0x190],eax
  5cad86:	mov    eax,DWORD PTR [rbp-0x194]
  5cad8c:	movsxd rdx,eax
  5cad8f:	mov    edx,DWORD PTR [rbp+rdx*4-0x5f0]
  5cad96:	sub    edx,0x1
  5cad99:	cdqe
  5cad9b:	mov    DWORD PTR [rbp+rax*4-0x5f0],edx
  5cada2:	mov    eax,DWORD PTR [rbp-0x180]
  5cada8:	cdqe
  5cadaa:	sub    QWORD PTR [rbp-0x270],rax
  5cadb1:	mov    BYTE PTR [rbp-0x600],0x35
  5cadb8:	mov    rax,QWORD PTR [rbp-0x188]
  5cadbf:	mov    rdi,rax
  5cadc2:	call   0x4b9eca
  5cadc7:	mov    DWORD PTR [rbp-0x5ff],eax
  5cadcd:	mov    eax,DWORD PTR [rbp-0x180]
  5cadd3:	mov    DWORD PTR [rbp-0x5fb],eax
  5cadd9:	mov    BYTE PTR [rbp-0x5f7],0x2
  5cade0:	mov    rax,QWORD PTR [rbp-0x188]
  5cade7:	lea    rdx,[rbp-0x600]
  5cadee:	mov    r8d,0x64
  5cadf4:	mov    ecx,0xa
  5cadf9:	mov    rsi,rax
  5cadfc:	mov    rax,QWORD PTR [rip+0x18c1be5]        # 0x1e8c9e8
  5cae03:	lea    rdi,[rax+0x2950]
  5cae0a:	call   0x64844a
  5cae0f:	add    DWORD PTR [rbp-0x198],0x1
  5cae16:	mov    rax,QWORD PTR [rbp-0x340]
  5cae1d:	add    rax,0x68c8
  5cae23:	mov    rdi,rax
  5cae26:	call   0x52cf82
  5cae2b:	cmp    eax,DWORD PTR [rbp-0x198]
  5cae31:	setg   al
  5cae34:	test   al,al
  5cae36:	jne    0x5cac4c
  5cae3c:	cmp    QWORD PTR [rbp-0x270],0x0
  5cae44:	jle    0x5cb1bb
  5cae4a:	mov    rax,QWORD PTR [rbp-0x708]
  5cae51:	add    rax,0x1c0
  5cae57:	mov    esi,0x16d
  5cae5c:	mov    rdi,rax
  5cae5f:	call   0x4d483a
  5cae64:	mov    DWORD PTR [rbp-0x17c],eax
  5cae6a:	cmp    DWORD PTR [rbp-0x17c],0x0
  5cae71:	je     0x5cb1bb
  5cae77:	mov    eax,DWORD PTR [rbp-0x17c]
  5cae7d:	and    eax,0xffff
  5cae82:	mov    DWORD PTR [rbp-0x178],eax
  5cae88:	mov    eax,DWORD PTR [rbp-0x178]
  5cae8e:	cdqe
  5cae90:	mov    rcx,rax
  5cae93:	imul   rcx,QWORD PTR [rbp-0x270]
  5cae9b:	movabs rdx,0xa3d70a3d70a3d70b
  5caea5:	mov    rax,rcx
  5caea8:	imul   rdx
  5caeab:	lea    rax,[rdx+rcx*1]
  5caeaf:	mov    rdx,rax
  5caeb2:	sar    rdx,0x6
  5caeb6:	mov    rax,rcx
  5caeb9:	sar    rax,0x3f
  5caebd:	mov    rcx,rdx
  5caec0:	sub    rcx,rax
  5caec3:	mov    rax,rcx
  5caec6:	mov    DWORD PTR [rbp-0x174],eax
  5caecc:	cmp    DWORD PTR [rbp-0x174],0x0
  5caed3:	jle    0x5cb1bb
  5caed9:	mov    rax,QWORD PTR [rbp-0x340]
  5caee0:	add    rax,0x5f28
  5caee6:	mov    rdi,rax
  5caee9:	call   0x53b546
  5caeee:	mov    QWORD PTR [rbp-0x170],rax
  5caef5:	cmp    QWORD PTR [rbp-0x170],0x0
  5caefd:	je     0x5cb1bb
  5caf03:	mov    eax,DWORD PTR [rbp-0x17c]
  5caf09:	shr    eax,0x10
  5caf0c:	mov    DWORD PTR [rbp-0x164],eax
  5caf12:	mov    DWORD PTR [rbp-0x160],0x0
  5caf1c:	mov    DWORD PTR [rbp-0x15c],0x0
  5caf26:	jmp    0x5cb094
  5caf2b:	mov    edx,DWORD PTR [rbp-0x15c]
  5caf31:	mov    rax,QWORD PTR [rbp-0x170]
  5caf38:	movsxd rdx,edx
  5caf3b:	add    rdx,0xb0
  5caf42:	movzx  eax,WORD PTR [rax+rdx*2+0x6]
  5caf47:	test   ax,ax
  5caf4a:	jle    0x5caf85
  5caf4c:	mov    edx,DWORD PTR [rbp-0x15c]
  5caf52:	mov    rax,QWORD PTR [rbp-0x170]
  5caf59:	movsxd rdx,edx
  5caf5c:	add    rdx,0xb0
  5caf63:	movzx  eax,WORD PTR [rax+rdx*2+0x6]
  5caf68:	movsx  ebx,ax
  5caf6b:	mov    rax,QWORD PTR [rbp-0x340]
  5caf72:	mov    rdi,rax
  5caf75:	call   0x4dcef4
  5caf7a:	cmp    ebx,eax
  5caf7c:	je     0x5caf85
  5caf7e:	mov    eax,0x1
  5caf83:	jmp    0x5caf8a
  5caf85:	mov    eax,0x0
  5caf8a:	test   al,al
  5caf8c:	je     0x5cb08d
  5caf92:	mov    edx,DWORD PTR [rbp-0x15c]
  5caf98:	mov    rax,QWORD PTR [rbp-0x170]
  5caf9f:	movsxd rdx,edx
  5cafa2:	add    rdx,0xb0
  5cafa9:	movzx  eax,WORD PTR [rax+rdx*2+0x6]
  5cafae:	movsx  edx,ax
  5cafb1:	mov    rax,QWORD PTR [rip+0x18c3510]        # 0x1e8e4c8
  5cafb8:	mov    rax,QWORD PTR [rax+0x12a9e0]
  5cafbf:	mov    esi,edx
  5cafc1:	mov    rdi,rax
  5cafc4:	call   0x4d4f3c
  5cafc9:	mov    QWORD PTR [rbp-0x158],rax
  5cafd0:	cmp    QWORD PTR [rbp-0x158],0x0
  5cafd8:	je     0x5cb08d
  5cafde:	mov    rax,QWORD PTR [rbp-0x158]
  5cafe5:	mov    rdi,rax
  5cafe8:	call   0x4e3452
  5cafed:	mov    QWORD PTR [rbp-0x150],rax
  5caff4:	cmp    QWORD PTR [rbp-0x150],0x0
  5caffc:	je     0x5cb023
  5caffe:	mov    rax,QWORD PTR [rbp-0x150]
  5cb005:	add    rax,0x1c0
  5cb00b:	mov    esi,0x16d
  5cb010:	mov    rdi,rax
  5cb013:	call   0x4d483a
  5cb018:	test   eax,eax
  5cb01a:	je     0x5cb023
  5cb01c:	mov    eax,0x1
  5cb021:	jmp    0x5cb028
  5cb023:	mov    eax,0x0
  5cb028:	test   al,al
  5cb02a:	je     0x5cb08d
  5cb02c:	mov    rax,QWORD PTR [rbp-0x150]
  5cb033:	mov    edx,DWORD PTR [rax+0xc]
  5cb036:	mov    rax,QWORD PTR [rbp-0x708]
  5cb03d:	mov    eax,DWORD PTR [rax+0xc]
  5cb040:	mov    esi,eax
  5cb042:	mov    rax,QWORD PTR [rip+0x18c347f]        # 0x1e8e4c8
  5cb049:	lea    rdi,[rax+0x28]
  5cb04d:	call   0x4ca0a4
  5cb052:	mov    DWORD PTR [rbp-0x148],eax
  5cb058:	cmp    DWORD PTR [rbp-0x148],0x0
  5cb05f:	js     0x5cb08d
  5cb061:	mov    eax,DWORD PTR [rbp-0x148]
  5cb067:	cmp    eax,DWORD PTR [rbp-0x164]
  5cb06d:	jg     0x5cb08d
  5cb06f:	mov    eax,DWORD PTR [rbp-0x160]
  5cb075:	cdqe
  5cb077:	mov    rdx,QWORD PTR [rbp-0x150]
  5cb07e:	mov    QWORD PTR [rbp+rax*8-0x6b0],rdx
  5cb086:	add    DWORD PTR [rbp-0x160],0x1
  5cb08d:	add    DWORD PTR [rbp-0x15c],0x1
  5cb094:	cmp    DWORD PTR [rbp-0x15c],0x7
  5cb09b:	setle  al
  5cb09e:	test   al,al
  5cb0a0:	jne    0x5caf2b
  5cb0a6:	cmp    DWORD PTR [rbp-0x160],0x0
  5cb0ad:	jle    0x5cb1bb
  5cb0b3:	mov    eax,DWORD PTR [rbp-0x174]
  5cb0b9:	mov    edx,eax
  5cb0bb:	sar    edx,0x1f
  5cb0be:	idiv   DWORD PTR [rbp-0x160]
  5cb0c4:	mov    DWORD PTR [rbp-0x144],eax
  5cb0ca:	cmp    DWORD PTR [rbp-0x144],0x0
  5cb0d1:	jne    0x5cb0dd
  5cb0d3:	mov    DWORD PTR [rbp-0x144],0x1
  5cb0dd:	mov    DWORD PTR [rbp-0x140],0x0
  5cb0e7:	jmp    0x5cb195
  5cb0ec:	mov    eax,DWORD PTR [rbp-0x144]
  5cb0f2:	mov    edx,eax
  5cb0f4:	neg    edx
  5cb0f6:	mov    eax,DWORD PTR [rbp-0x140]
  5cb0fc:	cdqe
  5cb0fe:	mov    rax,QWORD PTR [rbp+rax*8-0x6b0]
  5cb106:	add    rax,0x1c0
  5cb10c:	mov    ecx,0x1
  5cb111:	mov    esi,0x2
  5cb116:	mov    rdi,rax
  5cb119:	call   0x60abe0
  5cb11e:	mov    BYTE PTR [rbp-0x610],0x35
  5cb125:	mov    eax,DWORD PTR [rbp-0x140]
  5cb12b:	cdqe
  5cb12d:	mov    rax,QWORD PTR [rbp+rax*8-0x6b0]
  5cb135:	mov    rdi,rax
  5cb138:	call   0x4b9eca
  5cb13d:	mov    DWORD PTR [rbp-0x60f],eax
  5cb143:	mov    eax,DWORD PTR [rbp-0x144]
  5cb149:	mov    DWORD PTR [rbp-0x60b],eax
  5cb14f:	mov    BYTE PTR [rbp-0x607],0x0
  5cb156:	mov    eax,DWORD PTR [rbp-0x140]
  5cb15c:	cdqe
  5cb15e:	mov    rax,QWORD PTR [rbp+rax*8-0x6b0]
  5cb166:	lea    rdx,[rbp-0x610]
  5cb16d:	mov    r8d,0x64
  5cb173:	mov    ecx,0xa
  5cb178:	mov    rsi,rax
  5cb17b:	mov    rax,QWORD PTR [rip+0x18c1866]        # 0x1e8c9e8
  5cb182:	lea    rdi,[rax+0x2950]
  5cb189:	call   0x64844a
  5cb18e:	add    DWORD PTR [rbp-0x140],0x1
  5cb195:	mov    eax,DWORD PTR [rbp-0x140]
  5cb19b:	cmp    eax,DWORD PTR [rbp-0x160]
  5cb1a1:	setl   al
  5cb1a4:	test   al,al
  5cb1a6:	jne    0x5cb0ec
  5cb1ac:	mov    eax,DWORD PTR [rbp-0x174]
  5cb1b2:	cdqe
  5cb1b4:	sub    QWORD PTR [rbp-0x270],rax
  5cb1bb:	mov    rax,QWORD PTR [rbp-0x708]
  5cb1c2:	add    rax,0x1c0
  5cb1c8:	mov    esi,0xb5
  5cb1cd:	mov    rdi,rax
  5cb1d0:	call   0x4d483a
  5cb1d5:	test   eax,eax
  5cb1d7:	setne  al
  5cb1da:	test   al,al
  5cb1dc:	je     0x5cb2f0
  5cb1e2:	mov    rax,QWORD PTR [rbp-0x708]
  5cb1e9:	add    rax,0x1c0
  5cb1ef:	mov    esi,0xb5
  5cb1f4:	mov    rdi,rax
  5cb1f7:	call   0x4d483a
  5cb1fc:	cdqe
  5cb1fe:	mov    rcx,rax
  5cb201:	imul   rcx,QWORD PTR [rbp-0x270]
  5cb209:	movabs rdx,0xa3d70a3d70a3d70b
  5cb213:	mov    rax,rcx
  5cb216:	imul   rdx
  5cb219:	lea    rax,[rdx+rcx*1]
  5cb21d:	mov    rdx,rax
  5cb220:	sar    rdx,0x6
  5cb224:	mov    rax,rcx
  5cb227:	sar    rax,0x3f
  5cb22b:	mov    rcx,rdx
  5cb22e:	sub    rcx,rax
  5cb231:	mov    rax,rcx
  5cb234:	mov    DWORD PTR [rbp-0x13c],eax
  5cb23a:	cmp    DWORD PTR [rbp-0x13c],0x0
  5cb241:	jne    0x5cb24d
  5cb243:	mov    DWORD PTR [rbp-0x13c],0x1
  5cb24d:	mov    rax,QWORD PTR [rbp-0x708]
  5cb254:	lea    rbx,[rax+0x1c0]
  5cb25b:	mov    eax,DWORD PTR [rbp-0x13c]
  5cb261:	mov    ecx,0x1
  5cb266:	mov    edx,eax
  5cb268:	mov    esi,0xf
  5cb26d:	mov    rdi,rbx
  5cb270:	call   0x60abe0
  5cb275:	mov    rax,QWORD PTR [rbp-0x708]
  5cb27c:	add    rax,0x1c0
  5cb282:	mov    esi,0xf
  5cb287:	mov    rdi,rax
  5cb28a:	call   0x4d483a
  5cb28f:	mov    ebx,eax
  5cb291:	mov    rax,QWORD PTR [rbp-0x708]
  5cb298:	add    rax,0x1c0
  5cb29e:	mov    esi,0xe
  5cb2a3:	mov    rdi,rax
  5cb2a6:	call   0x4d483a
  5cb2ab:	cmp    ebx,eax
  5cb2ad:	setg   al
  5cb2b0:	test   al,al
  5cb2b2:	je     0x5cb2f0
  5cb2b4:	mov    rax,QWORD PTR [rbp-0x708]
  5cb2bb:	add    rax,0x1c0
  5cb2c1:	mov    esi,0xe
  5cb2c6:	mov    rdi,rax
  5cb2c9:	call   0x4d483a
  5cb2ce:	mov    rdx,QWORD PTR [rbp-0x708]
  5cb2d5:	lea    rbx,[rdx+0x1c0]
  5cb2dc:	mov    ecx,0x0
  5cb2e1:	mov    edx,eax
  5cb2e3:	mov    esi,0xf
  5cb2e8:	mov    rdi,rbx
  5cb2eb:	call   0x60abe0
  5cb2f0:	mov    rax,QWORD PTR [rbp-0x708]
  5cb2f7:	add    rax,0x1c0
  5cb2fd:	mov    esi,0x9b
  5cb302:	mov    rdi,rax
  5cb305:	call   0x4d483a
  5cb30a:	cmp    eax,0x6
  5cb30d:	jne    0x5cb334
  5cb30f:	mov    rax,QWORD PTR [rbp-0x720]
  5cb316:	add    rax,0x1c0
  5cb31c:	mov    esi,0x143
  5cb321:	mov    rdi,rax
  5cb324:	call   0x4d483a
  5cb329:	test   eax,eax
  5cb32b:	jle    0x5cb334
  5cb32d:	mov    eax,0x1
  5cb332:	jmp    0x5cb339
  5cb334:	mov    eax,0x0
  5cb339:	test   al,al
  5cb33b:	je     0x5cb39b
  5cb33d:	mov    rax,QWORD PTR [rbp-0x720]
  5cb344:	add    rax,0x1c0
  5cb34a:	mov    esi,0x143
  5cb34f:	mov    rdi,rax
  5cb352:	call   0x4d483a
  5cb357:	cdqe
  5cb359:	mov    rcx,rax
  5cb35c:	imul   rcx,QWORD PTR [rbp-0x270]
  5cb364:	movabs rdx,0xa3d70a3d70a3d70b
  5cb36e:	mov    rax,rcx
  5cb371:	imul   rdx
  5cb374:	lea    rax,[rdx+rcx*1]
  5cb378:	mov    rdx,rax
  5cb37b:	sar    rdx,0x6
  5cb37f:	mov    rax,rcx
  5cb382:	sar    rax,0x3f
  5cb386:	mov    rcx,rdx
  5cb389:	sub    rcx,rax
  5cb38c:	mov    rax,rcx
  5cb38f:	mov    QWORD PTR [rbp-0x270],rax
  5cb396:	jmp    0x5cb7a6
  5cb39b:	mov    rax,QWORD PTR [rbp-0x708]
  5cb3a2:	add    rax,0x1c0
  5cb3a8:	mov    esi,0x9b
  5cb3ad:	mov    rdi,rax
  5cb3b0:	call   0x4d483a
  5cb3b5:	cmp    eax,0x6
  5cb3b8:	jne    0x5cb3e1
  5cb3ba:	cmp    DWORD PTR [rbp-0x30c],0x9
  5cb3c1:	je     0x5cb3e8
  5cb3c3:	mov    rax,QWORD PTR [rbp-0x720]
  5cb3ca:	add    rax,0x1c0
  5cb3d0:	mov    esi,0x102
  5cb3d5:	mov    rdi,rax
  5cb3d8:	call   0x4d483a
  5cb3dd:	test   eax,eax
  5cb3df:	jne    0x5cb3e8
  5cb3e1:	mov    eax,0x1
  5cb3e6:	jmp    0x5cb3ed
  5cb3e8:	mov    eax,0x0
  5cb3ed:	test   al,al
  5cb3ef:	je     0x5cb7a6
  5cb3f5:	cmp    DWORD PTR [rbp-0x318],0x0
  5cb3fc:	je     0x5cb486
  5cb402:	mov    r12d,DWORD PTR [rbp-0x31c]
  5cb409:	mov    rax,QWORD PTR [rbp-0x708]
  5cb410:	add    rax,0x1c0
  5cb416:	mov    esi,0x9b
  5cb41b:	mov    rdi,rax
  5cb41e:	call   0x4d483a
  5cb423:	mov    rcx,QWORD PTR [rip+0x18c22de]        # 0x1e8d708
  5cb42a:	movsxd rbx,eax
  5cb42d:	movsxd rdx,r12d
  5cb430:	mov    rax,rdx
  5cb433:	shl    rax,0x3
  5cb437:	sub    rax,rdx
  5cb43a:	add    rax,rbx
  5cb43d:	movzx  eax,BYTE PTR [rax+rcx*1]
  5cb441:	movzx  eax,al
  5cb444:	mov    rcx,rax
  5cb447:	imul   rcx,QWORD PTR [rbp-0x270]
  5cb44f:	movabs rdx,0xa3d70a3d70a3d70b
  5cb459:	mov    rax,rcx
  5cb45c:	imul   rdx
  5cb45f:	lea    rax,[rdx+rcx*1]
  5cb463:	mov    rdx,rax
  5cb466:	sar    rdx,0x6
  5cb46a:	mov    rax,rcx
  5cb46d:	sar    rax,0x3f
  5cb471:	mov    rcx,rdx
  5cb474:	sub    rcx,rax
  5cb477:	mov    rax,rcx
  5cb47a:	mov    QWORD PTR [rbp-0x270],rax
  5cb481:	jmp    0x5cb7a6
  5cb486:	cmp    DWORD PTR [rbp-0x31c],0x0
  5cb48d:	je     0x5cb6ac
  5cb493:	mov    rax,QWORD PTR [rbp-0x708]
  5cb49a:	add    rax,0x1c0
  5cb4a0:	mov    esi,0x9b
  5cb4a5:	mov    rdi,rax
  5cb4a8:	call   0x4d483a
  5cb4ad:	cmp    eax,DWORD PTR [rbp-0x31c]
  5cb4b3:	sete   al
  5cb4b6:	test   al,al
  5cb4b8:	je     0x5cb542
  5cb4be:	mov    r12d,DWORD PTR [rbp-0x31c]
  5cb4c5:	mov    rax,QWORD PTR [rbp-0x708]
  5cb4cc:	add    rax,0x1c0
  5cb4d2:	mov    esi,0x9b
  5cb4d7:	mov    rdi,rax
  5cb4da:	call   0x4d483a
  5cb4df:	mov    rcx,QWORD PTR [rip+0x18c2222]        # 0x1e8d708
  5cb4e6:	movsxd rbx,eax
  5cb4e9:	movsxd rdx,r12d
  5cb4ec:	mov    rax,rdx
  5cb4ef:	shl    rax,0x3
  5cb4f3:	sub    rax,rdx
  5cb4f6:	add    rax,rbx
  5cb4f9:	movzx  eax,BYTE PTR [rax+rcx*1]
  5cb4fd:	movzx  eax,al
  5cb500:	mov    rcx,rax
  5cb503:	imul   rcx,QWORD PTR [rbp-0x270]
  5cb50b:	movabs rdx,0xa3d70a3d70a3d70b
  5cb515:	mov    rax,rcx
  5cb518:	imul   rdx
  5cb51b:	lea    rax,[rdx+rcx*1]
  5cb51f:	mov    rdx,rax
  5cb522:	sar    rdx,0x6
  5cb526:	mov    rax,rcx
  5cb529:	sar    rax,0x3f
  5cb52d:	mov    rcx,rdx
  5cb530:	sub    rcx,rax
  5cb533:	mov    rax,rcx
  5cb536:	mov    QWORD PTR [rbp-0x270],rax
  5cb53d:	jmp    0x5cb7a6
  5cb542:	mov    r12d,DWORD PTR [rbp-0x31c]
  5cb549:	mov    rax,QWORD PTR [rbp-0x708]
  5cb550:	add    rax,0x1c0
  5cb556:	mov    esi,0x9b
  5cb55b:	mov    rdi,rax
  5cb55e:	call   0x4d483a
  5cb563:	mov    rcx,QWORD PTR [rip+0x18c219e]        # 0x1e8d708
  5cb56a:	movsxd rbx,eax
  5cb56d:	movsxd rdx,r12d
  5cb570:	mov    rax,rdx
  5cb573:	shl    rax,0x3
  5cb577:	sub    rax,rdx
  5cb57a:	add    rax,rbx
  5cb57d:	movzx  eax,BYTE PTR [rax+rcx*1]
  5cb581:	cmp    al,0x64
  5cb583:	seta   al
  5cb586:	test   al,al
  5cb588:	je     0x5cb626
  5cb58e:	cvtsi2sd xmm0,QWORD PTR [rbp-0x270]
  5cb597:	movsd  QWORD PTR [rbp-0x738],xmm0
  5cb59f:	mov    r12d,DWORD PTR [rbp-0x31c]
  5cb5a6:	mov    rax,QWORD PTR [rbp-0x708]
  5cb5ad:	add    rax,0x1c0
  5cb5b3:	mov    esi,0x9b
  5cb5b8:	mov    rdi,rax
  5cb5bb:	call   0x4d483a
  5cb5c0:	mov    rcx,QWORD PTR [rip+0x18c2141]        # 0x1e8d708
  5cb5c7:	movsxd rbx,eax
  5cb5ca:	movsxd rdx,r12d
  5cb5cd:	mov    rax,rdx
  5cb5d0:	shl    rax,0x3
  5cb5d4:	sub    rax,rdx
  5cb5d7:	add    rax,rbx
  5cb5da:	movzx  eax,BYTE PTR [rax+rcx*1]
  5cb5de:	movzx  eax,al
  5cb5e1:	sub    eax,0x64
  5cb5e4:	cvtsi2sd xmm0,eax
  5cb5e8:	movsd  xmm1,QWORD PTR [rip+0xdc83e0]        # 0x13939d0
  5cb5f0:	mulsd  xmm0,xmm1
  5cb5f4:	movsd  xmm1,QWORD PTR [rip+0xdc83c4]        # 0x13939c0
  5cb5fc:	addsd  xmm0,xmm1
  5cb600:	mulsd  xmm0,QWORD PTR [rbp-0x738]
  5cb608:	movsd  xmm1,QWORD PTR [rip+0xdc83b0]        # 0x13939c0
  5cb610:	divsd  xmm0,xmm1
  5cb614:	cvttsd2si eax,xmm0
  5cb618:	cdqe
  5cb61a:	mov    QWORD PTR [rbp-0x270],rax
  5cb621:	jmp    0x5cb7a6
  5cb626:	mov    r12d,DWORD PTR [rbp-0x31c]
  5cb62d:	mov    rax,QWORD PTR [rbp-0x708]
  5cb634:	add    rax,0x1c0
  5cb63a:	mov    esi,0x9b
  5cb63f:	mov    rdi,rax
  5cb642:	call   0x4d483a
  5cb647:	mov    rcx,QWORD PTR [rip+0x18c20ba]        # 0x1e8d708
  5cb64e:	movsxd rbx,eax
  5cb651:	movsxd rdx,r12d
  5cb654:	mov    rax,rdx
  5cb657:	shl    rax,0x3
  5cb65b:	sub    rax,rdx
  5cb65e:	add    rax,rbx
  5cb661:	movzx  eax,BYTE PTR [rax+rcx*1]
  5cb665:	movzx  eax,al
  5cb668:	mov    rcx,rax
  5cb66b:	imul   rcx,QWORD PTR [rbp-0x270]
  5cb673:	movabs rdx,0xa3d70a3d70a3d70b
  5cb67d:	mov    rax,rcx
  5cb680:	imul   rdx
  5cb683:	lea    rax,[rdx+rcx*1]
  5cb687:	mov    rdx,rax
  5cb68a:	sar    rdx,0x6
  5cb68e:	mov    rax,rcx
  5cb691:	sar    rax,0x3f
  5cb695:	mov    rcx,rdx
  5cb698:	sub    rcx,rax
  5cb69b:	mov    rax,rcx
  5cb69e:	cdqe
  5cb6a0:	mov    QWORD PTR [rbp-0x270],rax
  5cb6a7:	jmp    0x5cb7a6
  5cb6ac:	mov    rax,QWORD PTR [rbp-0x720]
  5cb6b3:	add    rax,0x1c0
  5cb6b9:	mov    esi,0x9c
  5cb6be:	mov    rdi,rax
  5cb6c1:	call   0x4d483a
  5cb6c6:	mov    ebx,eax
  5cb6c8:	mov    rax,QWORD PTR [rbp-0x708]
  5cb6cf:	add    rax,0x1c0
  5cb6d5:	mov    esi,0x9b
  5cb6da:	mov    rdi,rax
  5cb6dd:	call   0x4d483a
  5cb6e2:	mov    rcx,QWORD PTR [rip+0x18c201f]        # 0x1e8d708
  5cb6e9:	movsxd rsi,eax
  5cb6ec:	movsxd rdx,ebx
  5cb6ef:	mov    rax,rdx
  5cb6f2:	shl    rax,0x3
  5cb6f6:	sub    rax,rdx
  5cb6f9:	add    rax,rsi
  5cb6fc:	movzx  eax,BYTE PTR [rax+rcx*1]
  5cb700:	movzx  eax,al
  5cb703:	mov    DWORD PTR [rbp-0x138],eax
  5cb709:	cmp    DWORD PTR [rbp-0x138],0x64
  5cb710:	jle    0x5cb75f
  5cb712:	cvtsi2sd xmm1,QWORD PTR [rbp-0x270]
  5cb71b:	mov    eax,DWORD PTR [rbp-0x138]
  5cb721:	sub    eax,0x64
  5cb724:	cvtsi2sd xmm0,eax
  5cb728:	movsd  xmm2,QWORD PTR [rip+0xdc82a8]        # 0x13939d8
  5cb730:	mulsd  xmm0,xmm2
  5cb734:	movsd  xmm2,QWORD PTR [rip+0xdc8284]        # 0x13939c0
  5cb73c:	addsd  xmm0,xmm2
  5cb740:	mulsd  xmm0,xmm1
  5cb744:	movsd  xmm1,QWORD PTR [rip+0xdc8274]        # 0x13939c0
  5cb74c:	divsd  xmm0,xmm1
  5cb750:	cvttsd2si eax,xmm0
  5cb754:	cdqe
  5cb756:	mov    QWORD PTR [rbp-0x270],rax
  5cb75d:	jmp    0x5cb7a6
  5cb75f:	mov    eax,DWORD PTR [rbp-0x138]
  5cb765:	cdqe
  5cb767:	mov    rcx,rax
  5cb76a:	imul   rcx,QWORD PTR [rbp-0x270]
  5cb772:	movabs rdx,0xa3d70a3d70a3d70b
  5cb77c:	mov    rax,rcx
  5cb77f:	imul   rdx
  5cb782:	lea    rax,[rdx+rcx*1]
  5cb786:	mov    rdx,rax
  5cb789:	sar    rdx,0x6
  5cb78d:	mov    rax,rcx
  5cb790:	sar    rax,0x3f
  5cb794:	mov    rcx,rdx
  5cb797:	sub    rcx,rax
  5cb79a:	mov    rax,rcx
  5cb79d:	cdqe
  5cb79f:	mov    QWORD PTR [rbp-0x270],rax
  5cb7a6:	mov    rdx,QWORD PTR [rbp-0x708]
  5cb7ad:	mov    rcx,QWORD PTR [rbp-0x720]
  5cb7b4:	mov    rax,QWORD PTR [rbp-0x708]
  5cb7bb:	mov    rsi,rcx
  5cb7be:	mov    rdi,rax
  5cb7c1:	call   0x5cf79c
  5cb7c6:	mov    DWORD PTR [rbp-0x134],eax
  5cb7cc:	mov    eax,DWORD PTR [rbp-0x134]
  5cb7d2:	mov    edi,eax
  5cb7d4:	call   0x4d4a00
  5cb7d9:	test   eax,eax
  5cb7db:	setne  al
  5cb7de:	test   al,al
  5cb7e0:	je     0x5cb86b
  5cb7e6:	mov    rdx,QWORD PTR [rbp-0x708]
  5cb7ed:	mov    rcx,QWORD PTR [rbp-0x720]
  5cb7f4:	mov    rax,QWORD PTR [rbp-0x708]
  5cb7fb:	mov    rsi,rcx
  5cb7fe:	mov    rdi,rax
  5cb801:	call   0x5cf9be
  5cb806:	mov    DWORD PTR [rbp-0x130],eax
  5cb80c:	mov    rax,QWORD PTR [rbp-0x270]
  5cb813:	mov    DWORD PTR [rbp-0x12c],eax
  5cb819:	mov    eax,DWORD PTR [rbp-0x130]
  5cb81f:	add    eax,0x64
  5cb822:	cdqe
  5cb824:	mov    rcx,rax
  5cb827:	imul   rcx,QWORD PTR [rbp-0x270]
  5cb82f:	movabs rdx,0xa3d70a3d70a3d70b
  5cb839:	mov    rax,rcx
  5cb83c:	imul   rdx
  5cb83f:	lea    rax,[rdx+rcx*1]
  5cb843:	mov    rdx,rax
  5cb846:	sar    rdx,0x6
  5cb84a:	mov    rax,rcx
  5cb84d:	sar    rax,0x3f
  5cb851:	mov    rcx,rdx
  5cb854:	sub    rcx,rax
  5cb857:	mov    rax,rcx
  5cb85a:	mov    QWORD PTR [rbp-0x270],rax
  5cb861:	mov    DWORD PTR [rbp-0x34c],0x1
  5cb86b:	mov    rdx,QWORD PTR [rbp-0x708]
  5cb872:	mov    rcx,QWORD PTR [rbp-0x720]
  5cb879:	mov    rax,QWORD PTR [rbp-0x708]
  5cb880:	mov    rsi,rcx
  5cb883:	mov    rdi,rax
  5cb886:	call   0x5cfc74
  5cb88b:	mov    DWORD PTR [rbp-0x128],eax
  5cb891:	mov    rax,QWORD PTR [rbp-0x270]
  5cb898:	mov    DWORD PTR [rbp-0x124],eax
  5cb89e:	mov    eax,DWORD PTR [rbp-0x128]
  5cb8a4:	cdqe
  5cb8a6:	mov    rcx,rax
  5cb8a9:	imul   rcx,QWORD PTR [rbp-0x270]
  5cb8b1:	movabs rdx,0x20c49ba5e353f7cf
  5cb8bb:	mov    rax,rcx
  5cb8be:	imul   rdx
  5cb8c1:	sar    rdx,0x7
  5cb8c5:	mov    rax,rcx
  5cb8c8:	sar    rax,0x3f
  5cb8cc:	mov    rcx,rdx
  5cb8cf:	sub    rcx,rax
  5cb8d2:	mov    rax,rcx
  5cb8d5:	mov    QWORD PTR [rbp-0x270],rax
  5cb8dc:	cmp    QWORD PTR [rbp-0x270],0x0
  5cb8e4:	jg     0x5cb8f1
  5cb8e6:	mov    QWORD PTR [rbp-0x270],0x1
  5cb8f1:	cmp    DWORD PTR [rbp-0x30c],0xb
  5cb8f8:	je     0x5cb941
  5cb8fa:	mov    rax,QWORD PTR [rbp-0x708]
  5cb901:	add    rax,0x1c0
  5cb907:	mov    esi,0x9b
  5cb90c:	mov    rdi,rax
  5cb90f:	call   0x4d483a
  5cb914:	cmp    eax,0x6
  5cb917:	sete   al
  5cb91a:	test   al,al
  5cb91c:	je     0x5cb941
  5cb91e:	mov    rax,QWORD PTR [rbp-0x720]
  5cb925:	add    rax,0x1c0
  5cb92b:	mov    esi,0x94
  5cb930:	mov    rdi,rax
  5cb933:	call   0x4d483a
  5cb938:	cdqe
  5cb93a:	add    QWORD PTR [rbp-0x270],rax
  5cb941:	cmp    QWORD PTR [rbp-0x270],0x1
  5cb949:	jle    0x5cbaf5
  5cb94f:	mov    rax,QWORD PTR [rbp-0x708]
  5cb956:	movzx  eax,BYTE PTR [rax+0x1250]
  5cb95d:	test   al,al
  5cb95f:	jne    0x5cba26
  5cb965:	mov    rax,QWORD PTR [rbp-0x708]
  5cb96c:	add    rax,0x1c0
  5cb972:	mov    esi,0x172
  5cb977:	mov    rdi,rax
  5cb97a:	call   0x4d483a
  5cb97f:	mov    DWORD PTR [rbp-0x120],eax
  5cb985:	cmp    DWORD PTR [rbp-0x120],0x0
  5cb98c:	jle    0x5cbaf5
  5cb992:	mov    eax,DWORD PTR [rbp-0x120]
  5cb998:	cdqe
  5cb99a:	mov    rdx,QWORD PTR [rbp-0x270]
  5cb9a1:	sub    rdx,0x1
  5cb9a5:	cmp    rax,rdx
  5cb9a8:	jg     0x5cb9e2
  5cb9aa:	mov    rax,QWORD PTR [rbp-0x708]
  5cb9b1:	add    rax,0x1c0
  5cb9b7:	mov    ecx,0x0
  5cb9bc:	mov    edx,0x0
  5cb9c1:	mov    esi,0x172
  5cb9c6:	mov    rdi,rax
  5cb9c9:	call   0x60abe0
  5cb9ce:	mov    eax,DWORD PTR [rbp-0x120]
  5cb9d4:	cdqe
  5cb9d6:	sub    QWORD PTR [rbp-0x270],rax
  5cb9dd:	jmp    0x5cbaf5
  5cb9e2:	mov    rax,QWORD PTR [rbp-0x270]
  5cb9e9:	mov    edx,0x1
  5cb9ee:	mov    ebx,edx
  5cb9f0:	sub    ebx,eax
  5cb9f2:	mov    eax,ebx
  5cb9f4:	mov    rdx,QWORD PTR [rbp-0x708]
  5cb9fb:	lea    rbx,[rdx+0x1c0]
  5cba02:	mov    ecx,0x1
  5cba07:	mov    edx,eax
  5cba09:	mov    esi,0x172
  5cba0e:	mov    rdi,rbx
  5cba11:	call   0x60abe0
  5cba16:	mov    QWORD PTR [rbp-0x270],0x1
  5cba21:	jmp    0x5cbaf5
  5cba26:	mov    rax,QWORD PTR [rbp-0x708]
  5cba2d:	movzx  eax,BYTE PTR [rax+0x1250]
  5cba34:	cmp    al,0x1
  5cba36:	jne    0x5cbaf5
  5cba3c:	mov    rax,QWORD PTR [rbp-0x708]
  5cba43:	add    rax,0x1c0
  5cba49:	mov    esi,0x173
  5cba4e:	mov    rdi,rax
  5cba51:	call   0x4d483a
  5cba56:	mov    DWORD PTR [rbp-0x11c],eax
  5cba5c:	cmp    DWORD PTR [rbp-0x11c],0x0
  5cba63:	jle    0x5cbaf5
  5cba69:	mov    eax,DWORD PTR [rbp-0x11c]
  5cba6f:	cdqe
  5cba71:	mov    rdx,QWORD PTR [rbp-0x270]
  5cba78:	sub    rdx,0x1
  5cba7c:	cmp    rax,rdx
  5cba7f:	jg     0x5cbab6
  5cba81:	mov    rax,QWORD PTR [rbp-0x708]
  5cba88:	add    rax,0x1c0
  5cba8e:	mov    ecx,0x0
  5cba93:	mov    edx,0x0
  5cba98:	mov    esi,0x173
  5cba9d:	mov    rdi,rax
  5cbaa0:	call   0x60abe0
  5cbaa5:	mov    eax,DWORD PTR [rbp-0x11c]
  5cbaab:	cdqe
  5cbaad:	sub    QWORD PTR [rbp-0x270],rax
  5cbab4:	jmp    0x5cbaf5
  5cbab6:	mov    rax,QWORD PTR [rbp-0x270]
  5cbabd:	mov    edx,0x1
  5cbac2:	mov    ecx,edx
  5cbac4:	sub    ecx,eax
  5cbac6:	mov    eax,ecx
  5cbac8:	mov    rdx,QWORD PTR [rbp-0x708]
  5cbacf:	lea    rbx,[rdx+0x1c0]
  5cbad6:	mov    ecx,0x1
  5cbadb:	mov    edx,eax
  5cbadd:	mov    esi,0x173
  5cbae2:	mov    rdi,rbx
  5cbae5:	call   0x60abe0
  5cbaea:	mov    QWORD PTR [rbp-0x270],0x1
  5cbaf5:	cmp    DWORD PTR [rbp-0x30c],0xb
  5cbafc:	jne    0x5cbb08
  5cbafe:	mov    DWORD PTR [rbp-0x30c],0xa
  5cbb08:	mov    eax,DWORD PTR [rbp-0x30c]
  5cbb0e:	sub    eax,0xa
  5cbb11:	mov    DWORD PTR [rbp-0x254],eax
  5cbb17:	cmp    DWORD PTR [rbp-0x254],0x0
  5cbb1e:	jns    0x5cbb2a
  5cbb20:	mov    DWORD PTR [rbp-0x254],0x0
  5cbb2a:	mov    eax,DWORD PTR [rbp-0x254]
  5cbb30:	cdqe
  5cbb32:	mov    eax,DWORD PTR [rbp+rax*4-0x430]
  5cbb39:	mov    rdx,QWORD PTR [rbp-0x708]
  5cbb40:	add    rdx,0x1c0
  5cbb47:	mov    esi,eax
  5cbb49:	mov    rdi,rdx
  5cbb4c:	call   0x4d483a
  5cbb51:	cdqe
  5cbb53:	cmp    rax,QWORD PTR [rbp-0x270]
  5cbb5a:	setl   al
  5cbb5d:	test   al,al
  5cbb5f:	je     0x5cbb91
  5cbb61:	mov    eax,DWORD PTR [rbp-0x254]
  5cbb67:	cdqe
  5cbb69:	mov    eax,DWORD PTR [rbp+rax*4-0x430]
  5cbb70:	mov    rdx,QWORD PTR [rbp-0x708]
  5cbb77:	add    rdx,0x1c0
  5cbb7e:	mov    esi,eax
  5cbb80:	mov    rdi,rdx
  5cbb83:	call   0x4d483a
  5cbb88:	cdqe
  5cbb8a:	mov    QWORD PTR [rbp-0x270],rax
  5cbb91:	cmp    DWORD PTR [rbp-0x254],0x0
  5cbb98:	jne    0x5cbbad
  5cbb9a:	mov    rax,QWORD PTR [rbp-0x708]
  5cbba1:	mov    edx,DWORD PTR [rbp-0x308]
  5cbba7:	mov    DWORD PTR [rax+0x1248],edx
  5cbbad:	cmp    DWORD PTR [rbp-0x254],0x2
  5cbbb4:	jle    0x5cbbd4
  5cbbb6:	mov    eax,DWORD PTR [rbp-0x308]
  5cbbbc:	mov    edx,eax
  5cbbbe:	lea    rsi,[rip+0xdbbdbb]        # 0x1387980
  5cbbc5:	mov    edi,0x1000003
  5cbbca:	mov    eax,0x0
  5cbbcf:	call   0xf6029c
  5cbbd4:	mov    eax,DWORD PTR [rbp-0x254]
  5cbbda:	mov    rdx,QWORD PTR [rbp-0x270]
  5cbbe1:	cdqe
  5cbbe3:	mov    DWORD PTR [rbp+rax*4-0x410],edx
  5cbbea:	mov    rax,QWORD PTR [rbp-0x270]
  5cbbf1:	add    DWORD PTR [rbp-0x320],eax
  5cbbf7:	jmp    0x5cc925
  5cbbfc:	mov    rax,QWORD PTR [rbp-0x708]
  5cbc03:	add    rax,0x1c0
  5cbc09:	mov    esi,0xc9
  5cbc0e:	mov    rdi,rax
  5cbc11:	call   0x4d483a
  5cbc16:	mov    edi,eax
  5cbc18:	call   0x4d4a00
  5cbc1d:	test   eax,eax
  5cbc1f:	sete   al
  5cbc22:	test   al,al
  5cbc24:	je     0x5cc8eb
  5cbc2a:	mov    eax,DWORD PTR [rbp-0x308]
  5cbc30:	mov    ecx,eax
  5cbc32:	imul   ecx,DWORD PTR [rbp-0x320]
  5cbc39:	mov    edx,0x51eb851f
  5cbc3e:	mov    eax,ecx
  5cbc40:	imul   edx
  5cbc42:	sar    edx,0x5
  5cbc45:	mov    eax,ecx
  5cbc47:	sar    eax,0x1f
  5cbc4a:	mov    ecx,edx
  5cbc4c:	sub    ecx,eax
  5cbc4e:	mov    eax,ecx
  5cbc50:	mov    DWORD PTR [rbp-0x420],eax
  5cbc56:	jmp    0x5cc925
  5cbc5b:	mov    rax,QWORD PTR [rbp-0x708]
  5cbc62:	add    rax,0x1c0
  5cbc68:	mov    esi,0xc8
  5cbc6d:	mov    rdi,rax
  5cbc70:	call   0x4d483a
  5cbc75:	mov    edi,eax
  5cbc77:	call   0x4d4a00
  5cbc7c:	test   eax,eax
  5cbc7e:	sete   al
  5cbc81:	test   al,al
  5cbc83:	je     0x5cc8ee
  5cbc89:	mov    eax,DWORD PTR [rbp-0x308]
  5cbc8f:	mov    ecx,eax
  5cbc91:	imul   ecx,DWORD PTR [rbp-0x320]
  5cbc98:	mov    edx,0x51eb851f
  5cbc9d:	mov    eax,ecx
  5cbc9f:	imul   edx
  5cbca1:	sar    edx,0x5
  5cbca4:	mov    eax,ecx
  5cbca6:	sar    eax,0x1f
  5cbca9:	mov    ecx,edx
  5cbcab:	sub    ecx,eax
  5cbcad:	mov    eax,ecx
  5cbcaf:	mov    DWORD PTR [rbp-0x41c],eax
  5cbcb5:	jmp    0x5cc925
  5cbcba:	mov    eax,DWORD PTR [rbp-0x308]
  5cbcc0:	mov    ecx,eax
  5cbcc2:	imul   ecx,DWORD PTR [rbp-0x320]
  5cbcc9:	mov    edx,0x51eb851f
  5cbcce:	mov    eax,ecx
  5cbcd0:	imul   edx
  5cbcd2:	sar    edx,0x5
  5cbcd5:	mov    eax,ecx
  5cbcd7:	sar    eax,0x1f
  5cbcda:	mov    ecx,edx
  5cbcdc:	sub    ecx,eax
  5cbcde:	mov    eax,ecx
  5cbce0:	mov    DWORD PTR [rbp-0x418],eax
  5cbce6:	jmp    0x5cc925
  5cbceb:	cmp    DWORD PTR [rbp-0x308],0x0
  5cbcf2:	jle    0x5cc8f1
  5cbcf8:	mov    rax,QWORD PTR [rbp-0x708]
  5cbcff:	mov    rdi,rax
  5cbd02:	call   0x5ffb94
  5cbd07:	mov    QWORD PTR [rbp-0x118],rax
  5cbd0e:	cmp    QWORD PTR [rbp-0x118],0x0
  5cbd16:	je     0x5cc8f4
  5cbd1c:	cmp    DWORD PTR [rbp-0x30c],0x13
  5cbd23:	jne    0x5cbd2c
  5cbd25:	mov    eax,0x2
  5cbd2a:	jmp    0x5cbd31
  5cbd2c:	mov    eax,0x1
  5cbd31:	mov    DWORD PTR [rbp-0x110],eax
  5cbd37:	mov    eax,DWORD PTR [rbp-0x110]
  5cbd3d:	mov    rdx,QWORD PTR [rbp-0x118]
  5cbd44:	add    rdx,0x3a8
  5cbd4b:	mov    esi,eax
  5cbd4d:	mov    rdi,rdx
  5cbd50:	call   0x76997c
  5cbd55:	mov    DWORD PTR [rbp-0x10c],eax
  5cbd5b:	cmp    DWORD PTR [rbp-0x10c],0x0
  5cbd62:	jle    0x5cc8f7
  5cbd68:	mov    rax,QWORD PTR [rip+0x18c2759]        # 0x1e8e4c8
  5cbd6f:	mov    rax,QWORD PTR [rax+0x12a9f8]
  5cbd76:	mov    edx,DWORD PTR [rbp-0x10c]
  5cbd7c:	mov    esi,edx
  5cbd7e:	mov    rdi,rax
  5cbd81:	call   0x4f3e80
  5cbd86:	mov    QWORD PTR [rbp-0x108],rax
  5cbd8d:	cmp    QWORD PTR [rbp-0x108],0x0
  5cbd95:	je     0x5cbdbc
  5cbd97:	mov    rax,QWORD PTR [rbp-0x108]
  5cbd9e:	movzx  eax,WORD PTR [rax+0x96]
  5cbda5:	cwde
  5cbda6:	mov    DWORD PTR [rbp-0xfc],eax
  5cbdac:	cmp    DWORD PTR [rbp-0xfc],0x0
  5cbdb3:	jle    0x5cbdbc
  5cbdb5:	mov    eax,0x1
  5cbdba:	jmp    0x5cbdc1
  5cbdbc:	mov    eax,0x0
  5cbdc1:	test   al,al
  5cbdc3:	je     0x5cc8fa
  5cbdc9:	mov    edx,DWORD PTR [rbp-0x110]
  5cbdcf:	mov    rsi,QWORD PTR [rbp-0x708]
  5cbdd6:	mov    rcx,QWORD PTR [rbp-0x118]
  5cbddd:	mov    ebx,DWORD PTR [rbp-0x308]
  5cbde3:	mov    rax,QWORD PTR [rbp-0x108]
  5cbdea:	mov    r8,rsi
  5cbded:	mov    esi,ebx
  5cbdef:	mov    rdi,rax
  5cbdf2:	call   0x74d3a4
  5cbdf7:	cmp    eax,DWORD PTR [rbp-0xfc]
  5cbdfd:	setne  al
  5cbe00:	test   al,al
  5cbe02:	je     0x5cc8fd
  5cbe08:	mov    rax,QWORD PTR [rbp-0x108]
  5cbe0f:	movzx  eax,WORD PTR [rax+0x96]
  5cbe16:	movsx  ebx,ax
  5cbe19:	mov    rax,QWORD PTR [rbp-0x108]
  5cbe20:	mov    rdi,rax
  5cbe23:	call   0x4b9eca
  5cbe28:	mov    edx,eax
  5cbe2a:	mov    rax,QWORD PTR [rbp-0x118]
  5cbe31:	mov    eax,DWORD PTR [rax+0x2fc]
  5cbe37:	mov    ecx,ebx
  5cbe39:	mov    esi,eax
  5cbe3b:	mov    rax,QWORD PTR [rip+0x18c0ba6]        # 0x1e8c9e8
  5cbe42:	lea    rdi,[rax+0x2950]
  5cbe49:	call   0x64e132
  5cbe4e:	jmp    0x5cc925
  5cbe53:	mov    rax,QWORD PTR [rbp-0x708]
  5cbe5a:	mov    rdi,rax
  5cbe5d:	call   0x4b9eee
  5cbe62:	test   eax,eax
  5cbe64:	setne  al
  5cbe67:	test   al,al
  5cbe69:	je     0x5cc900
  5cbe6f:	mov    rax,QWORD PTR [rbp-0x708]
  5cbe76:	mov    rdi,rax
  5cbe79:	call   0x5ffb94
  5cbe7e:	mov    QWORD PTR [rbp-0xf8],rax
  5cbe85:	mov    eax,DWORD PTR [rbp-0x308]
  5cbe8b:	mov    DWORD PTR [rbp-0xec],eax
  5cbe91:	mov    rax,QWORD PTR [rbp-0xf8]
  5cbe98:	add    rax,0x3a8
  5cbe9e:	mov    esi,0x2
  5cbea3:	mov    rdi,rax
  5cbea6:	call   0x4d4984
  5cbeab:	mov    DWORD PTR [rbp-0xe8],eax
  5cbeb1:	mov    eax,DWORD PTR [rbp-0xec]
  5cbeb7:	cmp    eax,DWORD PTR [rbp-0xe8]
  5cbebd:	jle    0x5cbecb
  5cbebf:	mov    eax,DWORD PTR [rbp-0xe8]
  5cbec5:	mov    DWORD PTR [rbp-0xec],eax
  5cbecb:	mov    eax,DWORD PTR [rbp-0xec]
  5cbed1:	mov    edx,eax
  5cbed3:	neg    edx
  5cbed5:	mov    rax,QWORD PTR [rbp-0xf8]
  5cbedc:	add    rax,0x3a8
  5cbee2:	mov    esi,0x2
  5cbee7:	mov    rdi,rax
  5cbeea:	call   0x768108
  5cbeef:	mov    rax,QWORD PTR [rbp-0x720]
  5cbef6:	mov    rdi,rax
  5cbef9:	call   0x5ffb94
  5cbefe:	mov    QWORD PTR [rbp-0xf8],rax
  5cbf05:	cmp    QWORD PTR [rbp-0xf8],0x0
  5cbf0d:	je     0x5cc903
  5cbf13:	mov    rax,QWORD PTR [rbp-0xf8]
  5cbf1a:	lea    rcx,[rax+0x3a8]
  5cbf21:	mov    eax,DWORD PTR [rbp-0xec]
  5cbf27:	mov    edx,eax
  5cbf29:	mov    esi,0x2
  5cbf2e:	mov    rdi,rcx
  5cbf31:	call   0x768108
  5cbf36:	jmp    0x5cc925
  5cbf3b:	mov    DWORD PTR [rbp-0x614],0x0
  5cbf45:	mov    rax,QWORD PTR [rbp-0x708]
  5cbf4c:	lea    rdx,[rax+0x1c0]
  5cbf53:	lea    rax,[rbp-0x614]
  5cbf5a:	mov    rsi,rax
  5cbf5d:	mov    rdi,rdx
  5cbf60:	call   0x60e0a4
  5cbf65:	mov    DWORD PTR [rbp-0xe4],eax
  5cbf6b:	cmp    DWORD PTR [rbp-0xe4],0x0
  5cbf72:	jle    0x5cc906
  5cbf78:	mov    eax,DWORD PTR [rbp-0x614]
  5cbf7e:	sub    eax,DWORD PTR [rbp-0x308]
  5cbf84:	mov    DWORD PTR [rbp-0x614],eax
  5cbf8a:	mov    eax,DWORD PTR [rbp-0x614]
  5cbf90:	test   eax,eax
  5cbf92:	jg     0x5cbf9e
  5cbf94:	mov    DWORD PTR [rbp-0x614],0x1
  5cbf9e:	mov    eax,DWORD PTR [rbp-0xe4]
  5cbfa4:	mov    esi,eax
  5cbfa6:	mov    rax,QWORD PTR [rip+0x18c1973]        # 0x1e8d920
  5cbfad:	mov    rdi,rax
  5cbfb0:	call   0x5d739c
  5cbfb5:	mov    DWORD PTR [rbp-0xe4],eax
  5cbfbb:	mov    eax,DWORD PTR [rbp-0x334]
  5cbfc1:	mov    esi,eax
  5cbfc3:	mov    rax,QWORD PTR [rip+0x18c1956]        # 0x1e8d920
  5cbfca:	mov    rdi,rax
  5cbfcd:	call   0x5d739c
  5cbfd2:	mov    DWORD PTR [rbp-0x334],eax
  5cbfd8:	mov    eax,DWORD PTR [rbp-0xe4]
  5cbfde:	mov    edx,0x0
  5cbfe3:	mov    esi,eax
  5cbfe5:	mov    rax,QWORD PTR [rip+0x18c1934]        # 0x1e8d920
  5cbfec:	mov    rdi,rax
  5cbfef:	call   0x5d71b8
  5cbff4:	mov    edx,DWORD PTR [rbp-0x614]
  5cbffa:	cmp    eax,edx
  5cbffc:	setl   al
  5cbfff:	test   al,al
  5cc001:	je     0x5cc025
  5cc003:	mov    eax,DWORD PTR [rbp-0xe4]
  5cc009:	mov    edx,0x0
  5cc00e:	mov    esi,eax
  5cc010:	mov    rax,QWORD PTR [rip+0x18c1909]        # 0x1e8d920
  5cc017:	mov    rdi,rax
  5cc01a:	call   0x5d71b8
  5cc01f:	mov    DWORD PTR [rbp-0x614],eax
  5cc025:	mov    eax,DWORD PTR [rbp-0x614]
  5cc02b:	movzx  ecx,al
  5cc02e:	mov    eax,DWORD PTR [rbp-0xe4]
  5cc034:	movsx  edx,ax
  5cc037:	mov    eax,DWORD PTR [rbp-0x334]
  5cc03d:	cwde
  5cc03e:	mov    rbx,QWORD PTR [rbp-0x720]
  5cc045:	add    rbx,0x14d8
  5cc04c:	mov    esi,eax
  5cc04e:	mov    rdi,rbx
  5cc051:	call   0x6b3e70
  5cc056:	mov    eax,DWORD PTR [rbp-0x614]
  5cc05c:	movsx  r13d,al
  5cc060:	mov    eax,DWORD PTR [rbp-0xe4]
  5cc066:	movsx  r12d,ax
  5cc06a:	mov    eax,DWORD PTR [rbp-0x334]
  5cc070:	movsx  ebx,ax
  5cc073:	mov    rax,QWORD PTR [rbp-0x720]
  5cc07a:	mov    rdi,rax
  5cc07d:	call   0x5ffb94
  5cc082:	mov    eax,DWORD PTR [rax+0x2fc]
  5cc088:	mov    r8d,r13d
  5cc08b:	mov    ecx,r12d
  5cc08e:	mov    edx,ebx
  5cc090:	mov    esi,eax
  5cc092:	mov    rax,QWORD PTR [rip+0x18c094f]        # 0x1e8c9e8
  5cc099:	lea    rdi,[rax+0x2950]
  5cc0a0:	call   0x64ca3c
  5cc0a5:	jmp    0x5cc925
  5cc0aa:	mov    rax,QWORD PTR [rbp-0x720]
  5cc0b1:	mov    rdi,rax
  5cc0b4:	call   0x5ffb94
  5cc0b9:	mov    QWORD PTR [rbp-0xe0],rax
  5cc0c0:	cmp    QWORD PTR [rbp-0xe0],0x0
  5cc0c8:	je     0x5cc909
  5cc0ce:	mov    rax,QWORD PTR [rbp-0xe0]
  5cc0d5:	add    rax,0x3a8
  5cc0db:	mov    esi,0x2
  5cc0e0:	mov    rdi,rax
  5cc0e3:	call   0x76997c
  5cc0e8:	mov    DWORD PTR [rbp-0xd4],eax
  5cc0ee:	cmp    DWORD PTR [rbp-0xd4],0x0
  5cc0f5:	jle    0x5cc90c
  5cc0fb:	mov    rax,QWORD PTR [rip+0x18c23c6]        # 0x1e8e4c8
  5cc102:	mov    rax,QWORD PTR [rax+0x12a9f8]
  5cc109:	mov    edx,DWORD PTR [rbp-0xd4]
  5cc10f:	mov    esi,edx
  5cc111:	mov    rdi,rax
  5cc114:	call   0x4f3e80
  5cc119:	mov    QWORD PTR [rbp-0xd0],rax
  5cc120:	cmp    QWORD PTR [rbp-0xd0],0x0
  5cc128:	je     0x5cc14f
  5cc12a:	mov    rax,QWORD PTR [rbp-0xd0]
  5cc131:	movzx  eax,WORD PTR [rax+0x96]
  5cc138:	cwde
  5cc139:	mov    DWORD PTR [rbp-0xc4],eax
  5cc13f:	cmp    DWORD PTR [rbp-0xc4],0x0
  5cc146:	jle    0x5cc14f
  5cc148:	mov    eax,0x1
  5cc14d:	jmp    0x5cc154
  5cc14f:	mov    eax,0x0
  5cc154:	test   al,al
  5cc156:	je     0x5cc90f
  5cc15c:	mov    rax,QWORD PTR [rbp-0xd0]
  5cc163:	movzx  eax,WORD PTR [rax+0x8a]
  5cc16a:	cwde
  5cc16b:	mov    ecx,eax
  5cc16d:	imul   ecx,DWORD PTR [rbp-0x308]
  5cc174:	mov    edx,0x51eb851f
  5cc179:	mov    eax,ecx
  5cc17b:	imul   edx
  5cc17d:	sar    edx,0x5
  5cc180:	mov    eax,ecx
  5cc182:	sar    eax,0x1f
  5cc185:	mov    ecx,edx
  5cc187:	sub    ecx,eax
  5cc189:	mov    eax,ecx
  5cc18b:	mov    DWORD PTR [rbp-0xc0],eax
  5cc191:	cmp    DWORD PTR [rbp-0xc0],0x0
  5cc198:	jg     0x5cc1a4
  5cc19a:	mov    DWORD PTR [rbp-0xc0],0x1
  5cc1a4:	mov    rcx,QWORD PTR [rbp-0x720]
  5cc1ab:	mov    rdx,QWORD PTR [rbp-0xe0]
  5cc1b2:	mov    ebx,DWORD PTR [rbp-0xc0]
  5cc1b8:	mov    rax,QWORD PTR [rbp-0xd0]
  5cc1bf:	mov    r8,rcx
  5cc1c2:	mov    rcx,rdx
  5cc1c5:	mov    edx,0x2
  5cc1ca:	mov    esi,ebx
  5cc1cc:	mov    rdi,rax
  5cc1cf:	call   0x74d3a4
  5cc1d4:	cmp    eax,DWORD PTR [rbp-0xc4]
  5cc1da:	setne  al
  5cc1dd:	test   al,al
  5cc1df:	je     0x5cc912
  5cc1e5:	mov    rax,QWORD PTR [rbp-0xd0]
  5cc1ec:	movzx  eax,WORD PTR [rax+0x96]
  5cc1f3:	movsx  ebx,ax
  5cc1f6:	mov    rax,QWORD PTR [rbp-0xd0]
  5cc1fd:	mov    rdi,rax
  5cc200:	call   0x4b9eca
  5cc205:	mov    edx,eax
  5cc207:	mov    rax,QWORD PTR [rbp-0xe0]
  5cc20e:	mov    eax,DWORD PTR [rax+0x2fc]
  5cc214:	mov    ecx,ebx
  5cc216:	mov    esi,eax
  5cc218:	mov    rax,QWORD PTR [rip+0x18c07c9]        # 0x1e8c9e8
  5cc21f:	lea    rdi,[rax+0x2950]
  5cc226:	call   0x64e132
  5cc22b:	jmp    0x5cc925
  5cc230:	mov    eax,DWORD PTR [rbp-0x308]
  5cc236:	mov    DWORD PTR [rbp-0x2f8],eax
  5cc23c:	jmp    0x5cc925
  5cc241:	mov    rax,QWORD PTR [rbp-0x708]
  5cc248:	lea    rcx,[rax+0x1c0]
  5cc24f:	mov    edx,DWORD PTR [rbp-0x2f8]
  5cc255:	mov    eax,DWORD PTR [rbp-0x308]
  5cc25b:	mov    esi,eax
  5cc25d:	mov    rdi,rcx
  5cc260:	call   0x60e2ca
  5cc265:	jmp    0x5cc925
  5cc26a:	mov    rax,QWORD PTR [rbp-0x708]
  5cc271:	mov    rdi,rax
  5cc274:	call   0x4b9eee
  5cc279:	test   eax,eax
  5cc27b:	jne    0x5cc2ad
  5cc27d:	mov    rax,QWORD PTR [rbp-0x708]
  5cc284:	movzx  eax,BYTE PTR [rax+0x1384]
  5cc28b:	test   al,al
  5cc28d:	jne    0x5cc2ad
  5cc28f:	mov    rax,QWORD PTR [rbp-0x708]
  5cc296:	movzx  eax,WORD PTR [rax+0xd6]
  5cc29d:	cwde
  5cc29e:	cmp    eax,DWORD PTR [rbp-0x308]
  5cc2a4:	jg     0x5cc2ad
  5cc2a6:	mov    eax,0x1
  5cc2ab:	jmp    0x5cc2b2
  5cc2ad:	mov    eax,0x0
  5cc2b2:	test   al,al
  5cc2b4:	je     0x5cc915
  5cc2ba:	mov    rax,QWORD PTR [rbp-0x708]
  5cc2c1:	mov    rax,QWORD PTR [rax+0x1218]
  5cc2c8:	test   rax,rax
  5cc2cb:	je     0x5cc918
  5cc2d1:	mov    DWORD PTR [rbp-0xbc],0x0
  5cc2db:	mov    rax,QWORD PTR [rbp-0x720]
  5cc2e2:	mov    rdi,rax
  5cc2e5:	call   0x5ffb94
  5cc2ea:	mov    QWORD PTR [rbp-0xb8],rax
  5cc2f1:	cmp    QWORD PTR [rbp-0xb8],0x0
  5cc2f9:	je     0x5cc592
  5cc2ff:	mov    rax,QWORD PTR [rbp-0x708]
  5cc306:	mov    rax,QWORD PTR [rax+0x1218]
  5cc30d:	mov    eax,DWORD PTR [rax+0x1c]
  5cc310:	mov    DWORD PTR [rbp-0xb0],eax
  5cc316:	mov    rax,QWORD PTR [rbp-0x708]
  5cc31d:	mov    rax,QWORD PTR [rax+0x1218]
  5cc324:	mov    edx,DWORD PTR [rax+0x20]
  5cc327:	mov    rax,QWORD PTR [rbp-0x708]
  5cc32e:	mov    rax,QWORD PTR [rax+0x1218]
  5cc335:	mov    eax,DWORD PTR [rax+0x1c]
  5cc338:	mov    ebx,edx
  5cc33a:	sub    ebx,eax
  5cc33c:	mov    eax,ebx
  5cc33e:	test   eax,eax
  5cc340:	jle    0x5cc37a
  5cc342:	call   0x44bee8
  5cc347:	mov    rdx,QWORD PTR [rbp-0x708]
  5cc34e:	mov    rdx,QWORD PTR [rdx+0x1218]
  5cc355:	mov    ecx,DWORD PTR [rdx+0x20]
  5cc358:	mov    rdx,QWORD PTR [rbp-0x708]
  5cc35f:	mov    rdx,QWORD PTR [rdx+0x1218]
  5cc366:	mov    edx,DWORD PTR [rdx+0x1c]
  5cc369:	sub    ecx,edx
  5cc36b:	mov    edx,eax
  5cc36d:	sar    edx,0x1f
  5cc370:	idiv   ecx
  5cc372:	mov    eax,edx
  5cc374:	add    DWORD PTR [rbp-0xb0],eax
  5cc37a:	cmp    DWORD PTR [rbp-0xb0],0x0
  5cc381:	jle    0x5cc592
  5cc387:	mov    rax,QWORD PTR [rbp-0x708]
  5cc38e:	mov    rax,QWORD PTR [rax+0x1218]
  5cc395:	mov    rax,QWORD PTR [rax+0x28]
  5cc399:	mov    edx,DWORD PTR [rbp-0xbc]
  5cc39f:	movsxd rdx,edx
  5cc3a2:	shl    rdx,0x4
  5cc3a6:	add    rax,rdx
  5cc3a9:	mov    eax,DWORD PTR [rax]
  5cc3ab:	test   eax,eax
  5cc3ad:	je     0x5cc592
  5cc3b3:	mov    rax,QWORD PTR [rbp-0x708]
  5cc3ba:	mov    rax,QWORD PTR [rax+0x1218]
  5cc3c1:	mov    rax,QWORD PTR [rax+0x28]
  5cc3c5:	mov    edx,DWORD PTR [rbp-0xbc]
  5cc3cb:	movsxd rdx,edx
  5cc3ce:	shl    rdx,0x4
  5cc3d2:	add    rax,rdx
  5cc3d5:	mov    eax,DWORD PTR [rax+0x4]
  5cc3d8:	test   eax,eax
  5cc3da:	je     0x5cc592
  5cc3e0:	mov    rax,QWORD PTR [rbp-0x708]
  5cc3e7:	mov    rax,QWORD PTR [rax+0x1218]
  5cc3ee:	mov    rax,QWORD PTR [rax+0x28]
  5cc3f2:	mov    edx,DWORD PTR [rbp-0xbc]
  5cc3f8:	movsxd rdx,edx
  5cc3fb:	shl    rdx,0x4
  5cc3ff:	add    rax,rdx
  5cc402:	mov    eax,DWORD PTR [rax+0x8]
  5cc405:	test   eax,eax
  5cc407:	je     0x5cc592
  5cc40d:	mov    rax,QWORD PTR [rbp-0x708]
  5cc414:	mov    rax,QWORD PTR [rax+0x1218]
  5cc41b:	mov    rax,QWORD PTR [rax+0x28]
  5cc41f:	mov    edx,DWORD PTR [rbp-0xbc]
  5cc425:	movsxd rdx,edx
  5cc428:	shl    rdx,0x4
  5cc42c:	add    rax,rdx
  5cc42f:	mov    ebx,DWORD PTR [rax+0x8]
  5cc432:	mov    rax,QWORD PTR [rbp-0x708]
  5cc439:	mov    rax,QWORD PTR [rax+0x1218]
  5cc440:	mov    rax,QWORD PTR [rax+0x28]
  5cc444:	mov    edx,DWORD PTR [rbp-0xbc]
  5cc44a:	movsxd rdx,edx
  5cc44d:	shl    rdx,0x4
  5cc451:	add    rax,rdx
  5cc454:	mov    ecx,DWORD PTR [rax+0x4]
  5cc457:	mov    rax,QWORD PTR [rbp-0x708]
  5cc45e:	mov    rax,QWORD PTR [rax+0x1218]
  5cc465:	mov    rax,QWORD PTR [rax+0x28]
  5cc469:	mov    edx,DWORD PTR [rbp-0xbc]
  5cc46f:	movsxd rdx,edx
  5cc472:	shl    rdx,0x4
  5cc476:	add    rax,rdx
  5cc479:	mov    eax,DWORD PTR [rax]
  5cc47b:	mov    edx,DWORD PTR [rbp-0xb0]
  5cc481:	mov    DWORD PTR [rsp],0x1
  5cc488:	mov    r9d,ebx
  5cc48b:	mov    r8d,ecx
  5cc48e:	mov    ecx,edx
  5cc490:	mov    edx,0x0
  5cc495:	mov    esi,eax
  5cc497:	mov    rax,QWORD PTR [rip+0x18c202a]        # 0x1e8e4c8
  5cc49e:	lea    rdi,[rax+0x12aa00]
  5cc4a5:	call   0x779c3a
  5cc4aa:	mov    DWORD PTR [rbp-0xac],eax
  5cc4b0:	cmp    DWORD PTR [rbp-0xac],0x0
  5cc4b7:	jle    0x5cc592
  5cc4bd:	mov    rax,QWORD PTR [rip+0x18c2004]        # 0x1e8e4c8
  5cc4c4:	mov    rax,QWORD PTR [rax+0x12a9f8]
  5cc4cb:	mov    edx,DWORD PTR [rbp-0xac]
  5cc4d1:	mov    esi,edx
  5cc4d3:	mov    rdi,rax
  5cc4d6:	call   0x4f3e80
  5cc4db:	mov    QWORD PTR [rbp-0xa8],rax
  5cc4e2:	cmp    QWORD PTR [rbp-0xa8],0x0
  5cc4ea:	je     0x5cc524
  5cc4ec:	mov    rax,QWORD PTR [rbp-0xb8]
  5cc4f3:	lea    rbx,[rax+0x3a8]
  5cc4fa:	mov    eax,DWORD PTR [rbp-0xac]
  5cc500:	mov    r9d,0x0
  5cc506:	mov    r8d,0xffffffff
  5cc50c:	mov    ecx,0xffffffff
  5cc511:	mov    edx,0x2
  5cc516:	mov    esi,eax
  5cc518:	mov    rdi,rbx
  5cc51b:	call   0x762d5e
  5cc520:	test   eax,eax
  5cc522:	jg     0x5cc52b
  5cc524:	mov    eax,0x1
  5cc529:	jmp    0x5cc530
  5cc52b:	mov    eax,0x0
  5cc530:	test   al,al
  5cc532:	je     0x5cc556
  5cc534:	mov    eax,DWORD PTR [rbp-0xac]
  5cc53a:	mov    edx,0x0
  5cc53f:	mov    esi,eax
  5cc541:	mov    rax,QWORD PTR [rip+0x18c1f80]        # 0x1e8e4c8
  5cc548:	lea    rdi,[rax+0x12aa00]
  5cc54f:	call   0x779e18
  5cc554:	jmp    0x5cc592
  5cc556:	mov    rax,QWORD PTR [rbp-0xa8]
  5cc55d:	mov    rdi,rax
  5cc560:	call   0x74d0b6
  5cc565:	mov    rdx,rax
  5cc568:	mov    rax,QWORD PTR [rbp-0xb8]
  5cc56f:	mov    eax,DWORD PTR [rax+0x2fc]
  5cc575:	mov    rcx,rdx
  5cc578:	mov    edx,0x4
  5cc57d:	mov    esi,eax
  5cc57f:	mov    rax,QWORD PTR [rip+0x18c0462]        # 0x1e8c9e8
  5cc586:	lea    rdi,[rax+0x2950]
  5cc58d:	call   0x64e25a
  5cc592:	mov    rax,QWORD PTR [rbp-0x708]
  5cc599:	mov    BYTE PTR [rax+0x1384],0x1
  5cc5a0:	jmp    0x5cc925
  5cc5a5:	mov    eax,DWORD PTR [rbp-0x308]
  5cc5ab:	mov    DWORD PTR [rbp-0x2ec],eax
  5cc5b1:	jmp    0x5cc925
  5cc5b6:	mov    DWORD PTR [rbp-0x618],0x0
  5cc5c0:	mov    DWORD PTR [rbp-0x61c],0x0
  5cc5ca:	lea    rcx,[rbp-0x61c]
  5cc5d1:	lea    rdx,[rbp-0x618]
  5cc5d8:	mov    rax,QWORD PTR [rbp-0x708]
  5cc5df:	mov    DWORD PTR [rsp+0x8],0x0
  5cc5e7:	mov    QWORD PTR [rsp],0x0
  5cc5ef:	mov    r9d,0x0
  5cc5f5:	mov    r8,rcx
  5cc5f8:	mov    rcx,rdx
  5cc5fb:	mov    rdx,rax
  5cc5fe:	mov    esi,0x23f
  5cc603:	mov    rax,QWORD PTR [rip+0x18c03de]        # 0x1e8c9e8
  5cc60a:	lea    rdi,[rax+0x38]
  5cc60e:	call   0x710f22
  5cc613:	test   eax,eax
  5cc615:	sete   al
  5cc618:	test   al,al
  5cc61a:	jne    0x5cc91b
  5cc620:	mov    rax,QWORD PTR [rbp-0x720]
  5cc627:	lea    rdx,[rbp-0x624]
  5cc62e:	lea    rcx,[rbp-0x620]
  5cc635:	mov    rsi,rcx
  5cc638:	mov    rdi,rax
  5cc63b:	call   0x5ffc8a
  5cc640:	mov    ecx,DWORD PTR [rbp-0x624]
  5cc646:	mov    edx,DWORD PTR [rbp-0x620]
  5cc64c:	mov    rax,QWORD PTR [rbp-0x708]
  5cc653:	mov    r9d,0x0
  5cc659:	mov    r8d,0x0
  5cc65f:	mov    rsi,rax
  5cc662:	mov    rax,QWORD PTR [rip+0x18c037f]        # 0x1e8c9e8
  5cc669:	lea    rdi,[rax+0x3420]
  5cc670:	call   0x6401f0
  5cc675:	mov    rax,QWORD PTR [rbp-0x708]
  5cc67c:	mov    edx,0x1
  5cc681:	mov    esi,0x1000000
  5cc686:	mov    rdi,rax
  5cc689:	call   0x5a9398
  5cc68e:	mov    rax,QWORD PTR [rbp-0x708]
  5cc695:	mov    edx,0x1
  5cc69a:	mov    esi,0x10
  5cc69f:	mov    rdi,rax
  5cc6a2:	call   0x5a9398
  5cc6a7:	jmp    0x5cc925
  5cc6ac:	mov    rax,QWORD PTR [rbp-0x708]
  5cc6b3:	mov    rdi,rax
  5cc6b6:	call   0x4b9eee
  5cc6bb:	test   eax,eax
  5cc6bd:	sete   al
  5cc6c0:	test   al,al
  5cc6c2:	jne    0x5cc91e
  5cc6c8:	mov    rax,QWORD PTR [rbp-0x720]
  5cc6cf:	lea    rdx,[rbp-0x62c]
  5cc6d6:	lea    rcx,[rbp-0x628]
  5cc6dd:	mov    rsi,rcx
  5cc6e0:	mov    rdi,rax
  5cc6e3:	call   0x5ffc8a
  5cc6e8:	mov    rax,QWORD PTR [rbp-0x708]
  5cc6ef:	lea    rdx,[rbp-0x634]
  5cc6f6:	lea    rcx,[rbp-0x630]
  5cc6fd:	mov    rsi,rcx
  5cc700:	mov    rdi,rax
  5cc703:	call   0x5ffc8a
  5cc708:	mov    edx,DWORD PTR [rbp-0x628]
  5cc70e:	mov    eax,DWORD PTR [rbp-0x630]
  5cc714:	cmp    edx,eax
  5cc716:	jne    0x5cc72c
  5cc718:	mov    edx,DWORD PTR [rbp-0x62c]
  5cc71e:	mov    eax,DWORD PTR [rbp-0x634]
  5cc724:	cmp    edx,eax
  5cc726:	je     0x5cc921
  5cc72c:	mov    ecx,DWORD PTR [rbp-0x634]
  5cc732:	mov    edx,DWORD PTR [rbp-0x630]
  5cc738:	mov    rax,QWORD PTR [rbp-0x720]
  5cc73f:	mov    r9d,0x0
  5cc745:	mov    r8d,0x0
  5cc74b:	mov    rsi,rax
  5cc74e:	mov    rax,QWORD PTR [rip+0x18c0293]        # 0x1e8c9e8
  5cc755:	lea    rdi,[rax+0x3420]
  5cc75c:	call   0x6401f0
  5cc761:	mov    ecx,DWORD PTR [rbp-0x62c]
  5cc767:	mov    edx,DWORD PTR [rbp-0x628]
  5cc76d:	mov    rax,QWORD PTR [rbp-0x708]
  5cc774:	mov    r9d,0x0
  5cc77a:	mov    r8d,0x0
  5cc780:	mov    rsi,rax
  5cc783:	mov    rax,QWORD PTR [rip+0x18c025e]        # 0x1e8c9e8
  5cc78a:	lea    rdi,[rax+0x3420]
  5cc791:	call   0x6401f0
  5cc796:	mov    rax,QWORD PTR [rbp-0x720]
  5cc79d:	mov    edx,0x1
  5cc7a2:	mov    esi,0x1000000
  5cc7a7:	mov    rdi,rax
  5cc7aa:	call   0x5a9398
  5cc7af:	mov    rax,QWORD PTR [rbp-0x708]
  5cc7b6:	mov    edx,0x1
  5cc7bb:	mov    esi,0x1000000
  5cc7c0:	mov    rdi,rax
  5cc7c3:	call   0x5a9398
  5cc7c8:	mov    rax,QWORD PTR [rbp-0x720]
  5cc7cf:	mov    edx,0x1
  5cc7d4:	mov    esi,0x10
  5cc7d9:	mov    rdi,rax
  5cc7dc:	call   0x5a9398
  5cc7e1:	mov    rax,QWORD PTR [rbp-0x708]
  5cc7e8:	mov    edx,0x1
  5cc7ed:	mov    esi,0x10
  5cc7f2:	mov    rdi,rax
  5cc7f5:	call   0x5a9398
  5cc7fa:	jmp    0x5cc925
  5cc7ff:	mov    rax,QWORD PTR [rbp-0x720]
  5cc806:	lea    rdx,[rbp-0x63c]
  5cc80d:	lea    rcx,[rbp-0x638]
  5cc814:	mov    rsi,rcx
  5cc817:	mov    rdi,rax
  5cc81a:	call   0x5ffc8a
  5cc81f:	mov    rax,QWORD PTR [rbp-0x708]
  5cc826:	lea    rdx,[rbp-0x644]
  5cc82d:	lea    rcx,[rbp-0x640]
  5cc834:	mov    rsi,rcx
  5cc837:	mov    rdi,rax
  5cc83a:	call   0x5ffc8a
  5cc83f:	mov    edx,DWORD PTR [rbp-0x638]
  5cc845:	mov    eax,DWORD PTR [rbp-0x640]
  5cc84b:	cmp    edx,eax
  5cc84d:	jne    0x5cc863
  5cc84f:	mov    edx,DWORD PTR [rbp-0x63c]
  5cc855:	mov    eax,DWORD PTR [rbp-0x644]
  5cc85b:	cmp    edx,eax
  5cc85d:	je     0x5cc924
  5cc863:	mov    eax,DWORD PTR [rbp-0x644]
  5cc869:	cdqe
  5cc86b:	mov    rcx,rax
  5cc86e:	mov    eax,DWORD PTR [rbp-0x640]
  5cc874:	cdqe
  5cc876:	mov    rdx,rax
  5cc879:	mov    rax,QWORD PTR [rbp-0x720]
  5cc880:	mov    DWORD PTR [rsp],0x0
  5cc887:	mov    r9d,0x1
  5cc88d:	mov    r8d,0x0
  5cc893:	mov    esi,0xe
  5cc898:	mov    rdi,rax
  5cc89b:	call   0x5ab1b0
  5cc8a0:	jmp    0x5cc925
  5cc8a5:	mov    ebx,DWORD PTR [rbp-0x334]
  5cc8ab:	mov    rcx,QWORD PTR [rbp-0x708]
  5cc8b2:	mov    rdx,QWORD PTR [rbp-0x720]
  5cc8b9:	mov    eax,DWORD PTR [rbp-0x308]
  5cc8bf:	mov    r8d,ebx
  5cc8c2:	mov    esi,eax
  5cc8c4:	mov    rax,QWORD PTR [rip+0x18c011d]        # 0x1e8c9e8
  5cc8cb:	lea    rdi,[rax+0x28d0]
  5cc8d2:	call   0xb2067a
  5cc8d7:	jmp    0x5cc925
  5cc8d9:	nop
  5cc8da:	jmp    0x5cc925
  5cc8dc:	nop
  5cc8dd:	jmp    0x5cc925
  5cc8df:	nop
  5cc8e0:	jmp    0x5cc925
  5cc8e2:	nop
  5cc8e3:	jmp    0x5cc925
  5cc8e5:	nop
  5cc8e6:	jmp    0x5cc925
  5cc8e8:	nop
  5cc8e9:	jmp    0x5cc925
  5cc8eb:	nop
  5cc8ec:	jmp    0x5cc925
  5cc8ee:	nop
  5cc8ef:	jmp    0x5cc925
  5cc8f1:	nop
  5cc8f2:	jmp    0x5cc925
  5cc8f4:	nop
  5cc8f5:	jmp    0x5cc925
  5cc8f7:	nop
  5cc8f8:	jmp    0x5cc925
  5cc8fa:	nop
  5cc8fb:	jmp    0x5cc925
  5cc8fd:	nop
  5cc8fe:	jmp    0x5cc925
  5cc900:	nop
  5cc901:	jmp    0x5cc925
  5cc903:	nop
  5cc904:	jmp    0x5cc925
  5cc906:	nop
  5cc907:	jmp    0x5cc925
  5cc909:	nop
  5cc90a:	jmp    0x5cc925
  5cc90c:	nop
  5cc90d:	jmp    0x5cc925
  5cc90f:	nop
  5cc910:	jmp    0x5cc925
  5cc912:	nop
  5cc913:	jmp    0x5cc925
  5cc915:	nop
  5cc916:	jmp    0x5cc925
  5cc918:	nop
  5cc919:	jmp    0x5cc925
  5cc91b:	nop
  5cc91c:	jmp    0x5cc925
  5cc91e:	nop
  5cc91f:	jmp    0x5cc925
  5cc921:	nop
  5cc922:	jmp    0x5cc925
  5cc924:	nop
  5cc925:	add    DWORD PTR [rbp-0x2c0],0x1
  5cc92c:	mov    eax,DWORD PTR [rbp-0x2c0]
  5cc932:	cmp    eax,DWORD PTR [rbp-0x70c]
  5cc938:	setl   al
  5cc93b:	test   al,al
  5cc93d:	jne    0x5c6233
  5cc943:	cmp    DWORD PTR [rbp-0x2d8],0x0
  5cc94a:	jg     0x5cc9a6
  5cc94c:	mov    rax,QWORD PTR [rbp-0x708]
  5cc953:	mov    rdi,rax
  5cc956:	call   0x4b9eee
  5cc95b:	test   eax,eax
  5cc95d:	je     0x5cc966
  5cc95f:	mov    eax,0x8
  5cc964:	jmp    0x5cc96b
  5cc966:	mov    eax,0x9
  5cc96b:	mov    DWORD PTR [rbp-0xa0],eax
  5cc971:	mov    eax,DWORD PTR [rbp-0xa0]
  5cc977:	mov    rdx,rax
  5cc97a:	mov    rax,QWORD PTR [rbp-0x708]
  5cc981:	mov    DWORD PTR [rsp],0x0
  5cc988:	mov    r9d,0x1
  5cc98e:	mov    r8d,0x0
  5cc994:	mov    ecx,0x0
  5cc999:	mov    esi,0xc
  5cc99e:	mov    rdi,rax
  5cc9a1:	call   0x5ab1b0
  5cc9a6:	mov    DWORD PTR [rbp-0x9c],0x0
  5cc9b0:	jmp    0x5ccc85
  5cc9b5:	mov    eax,DWORD PTR [rbp-0x9c]
  5cc9bb:	cdqe
  5cc9bd:	mov    eax,DWORD PTR [rbp+rax*4-0x410]
  5cc9c4:	test   eax,eax
  5cc9c6:	jle    0x5ccc7e
  5cc9cc:	mov    eax,DWORD PTR [rbp-0x9c]
  5cc9d2:	cdqe
  5cc9d4:	mov    eax,DWORD PTR [rbp+rax*4-0x410]
  5cc9db:	mov    edx,eax
  5cc9dd:	neg    edx
  5cc9df:	mov    eax,DWORD PTR [rbp-0x9c]
  5cc9e5:	cdqe
  5cc9e7:	mov    eax,DWORD PTR [rbp+rax*4-0x430]
  5cc9ee:	mov    rcx,QWORD PTR [rbp-0x708]
  5cc9f5:	lea    rbx,[rcx+0x1c0]
  5cc9fc:	mov    ecx,0x1
  5cca01:	mov    esi,eax
  5cca03:	mov    rdi,rbx
  5cca06:	call   0x60abe0
  5cca0b:	mov    rax,QWORD PTR [rbp-0x708]
  5cca12:	add    rax,0x1c0
  5cca18:	mov    esi,0xf3
  5cca1d:	mov    rdi,rax
  5cca20:	call   0x4d483a
  5cca25:	mov    DWORD PTR [rbp-0x98],eax
  5cca2b:	mov    eax,DWORD PTR [rbp-0x98]
  5cca31:	and    eax,0xffff
  5cca36:	mov    DWORD PTR [rbp-0x94],eax
  5cca3c:	mov    eax,DWORD PTR [rbp-0x98]
  5cca42:	sar    eax,0x10
  5cca45:	and    eax,0xff
  5cca4a:	mov    DWORD PTR [rbp-0x90],eax
  5cca50:	cmp    DWORD PTR [rbp-0x90],0x0
  5cca57:	jns    0x5cca63
  5cca59:	mov    DWORD PTR [rbp-0x90],0x0
  5cca63:	mov    eax,DWORD PTR [rbp-0x98]
  5cca69:	sar    eax,0x18
  5cca6c:	mov    DWORD PTR [rbp-0x8c],eax
  5cca72:	mov    eax,DWORD PTR [rbp-0x9c]
  5cca78:	cdqe
  5cca7a:	mov    eax,DWORD PTR [rbp+rax*4-0x430]
  5cca81:	cmp    eax,0x2
  5cca84:	jne    0x5ccb46
  5cca8a:	mov    eax,DWORD PTR [rbp-0x9c]
  5cca90:	cdqe
  5cca92:	mov    eax,DWORD PTR [rbp+rax*4-0x410]
  5cca99:	neg    eax
  5cca9b:	test   eax,eax
  5cca9d:	jns    0x5ccb46
  5ccaa3:	mov    eax,DWORD PTR [rbp-0x94]
  5ccaa9:	mov    edi,eax
  5ccaab:	call   0x4d4a00
  5ccab0:	test   eax,eax
  5ccab2:	je     0x5ccb46
  5ccab8:	cmp    DWORD PTR [rbp-0x8c],0x0
  5ccabf:	jle    0x5ccae3
  5ccac1:	mov    rax,QWORD PTR [rbp-0x708]
  5ccac8:	add    rax,0x1c0
  5ccace:	mov    esi,0xbd
  5ccad3:	mov    rdi,rax
  5ccad6:	call   0x4d483a
  5ccadb:	cmp    eax,DWORD PTR [rbp-0x8c]
  5ccae1:	jl     0x5ccb46
  5ccae3:	mov    rax,QWORD PTR [rbp-0x708]
  5ccaea:	add    rax,0x1c0
  5ccaf0:	mov    esi,0xbd
  5ccaf5:	mov    rdi,rax
  5ccaf8:	call   0x4d483a
  5ccafd:	mov    ebx,eax
  5ccaff:	mov    rax,QWORD PTR [rbp-0x708]
  5ccb06:	add    rax,0x1c0
  5ccb0c:	mov    esi,0xbc
  5ccb11:	mov    rdi,rax
  5ccb14:	call   0x4d483a
  5ccb19:	cmp    ebx,eax
  5ccb1b:	jge    0x5ccb46
  5ccb1d:	mov    rax,QWORD PTR [rbp-0x708]
  5ccb24:	add    rax,0x1c0
  5ccb2a:	mov    esi,0xf
  5ccb2f:	mov    rdi,rax
  5ccb32:	call   0x4d483a
  5ccb37:	cmp    eax,DWORD PTR [rbp-0x90]
  5ccb3d:	jl     0x5ccb46
  5ccb3f:	mov    eax,0x1
  5ccb44:	jmp    0x5ccb4b
  5ccb46:	mov    eax,0x0
  5ccb4b:	test   al,al
  5ccb4d:	je     0x5ccb9c
  5ccb4f:	mov    eax,DWORD PTR [rbp-0x90]
  5ccb55:	mov    edx,eax
  5ccb57:	neg    edx
  5ccb59:	mov    rax,QWORD PTR [rbp-0x708]
  5ccb60:	add    rax,0x1c0
  5ccb66:	mov    ecx,0x1
  5ccb6b:	mov    esi,0xf
  5ccb70:	mov    rdi,rax
  5ccb73:	call   0x60abe0
  5ccb78:	mov    rax,QWORD PTR [rbp-0x708]
  5ccb7f:	add    rax,0x1c0
  5ccb85:	mov    ecx,0x1
  5ccb8a:	mov    edx,0x1
  5ccb8f:	mov    esi,0xbd
  5ccb94:	mov    rdi,rax
  5ccb97:	call   0x60abe0
  5ccb9c:	cmp    DWORD PTR [rbp-0x9c],0x0
  5ccba3:	jne    0x5ccbd8
  5ccba5:	mov    eax,DWORD PTR [rbp-0x9c]
  5ccbab:	cdqe
  5ccbad:	mov    edx,DWORD PTR [rbp+rax*4-0x410]
  5ccbb4:	mov    rax,QWORD PTR [rbp-0x708]
  5ccbbb:	lea    rbx,[rax+0x1240]
  5ccbc2:	mov    ecx,DWORD PTR [rbp-0x2ec]
  5ccbc8:	mov    eax,DWORD PTR [rbp-0x32c]
  5ccbce:	mov    esi,eax
  5ccbd0:	mov    rdi,rbx
  5ccbd3:	call   0x5e0a46
  5ccbd8:	mov    eax,DWORD PTR [rbp-0x9c]
  5ccbde:	add    eax,0x35
  5ccbe1:	mov    BYTE PTR [rbp-0x450],al
  5ccbe7:	mov    rax,QWORD PTR [rbp-0x708]
  5ccbee:	mov    rdi,rax
  5ccbf1:	call   0x4b9eca
  5ccbf6:	mov    DWORD PTR [rbp-0x44f],eax
  5ccbfc:	mov    eax,DWORD PTR [rbp-0x9c]
  5ccc02:	cdqe
  5ccc04:	mov    eax,DWORD PTR [rbp+rax*4-0x410]
  5ccc0b:	mov    DWORD PTR [rbp-0x44b],eax
  5ccc11:	cmp    DWORD PTR [rbp-0x9c],0x0
  5ccc18:	jne    0x5ccc4f
  5ccc1a:	mov    rax,QWORD PTR [rbp-0x708]
  5ccc21:	mov    rdi,rax
  5ccc24:	call   0x4b9eee
  5ccc29:	test   eax,eax
  5ccc2b:	je     0x5ccc34
  5ccc2d:	mov    eax,0x0
  5ccc32:	jmp    0x5ccc39
  5ccc34:	mov    eax,0x2
  5ccc39:	mov    BYTE PTR [rbp-0x447],al
  5ccc3f:	cmp    DWORD PTR [rbp-0x34c],0x0
  5ccc46:	je     0x5ccc4f
  5ccc48:	mov    BYTE PTR [rbp-0x447],0x3
  5ccc4f:	mov    rax,QWORD PTR [rbp-0x708]
  5ccc56:	lea    rdx,[rbp-0x450]
  5ccc5d:	mov    r8d,0x64
  5ccc63:	mov    ecx,0xa
  5ccc68:	mov    rsi,rax
  5ccc6b:	mov    rax,QWORD PTR [rip+0x18bfd76]        # 0x1e8c9e8
  5ccc72:	lea    rdi,[rax+0x2950]
  5ccc79:	call   0x64844a
  5ccc7e:	add    DWORD PTR [rbp-0x9c],0x1
  5ccc85:	cmp    DWORD PTR [rbp-0x9c],0x2
  5ccc8c:	setle  al
  5ccc8f:	test   al,al
  5ccc91:	jne    0x5cc9b5
  5ccc97:	mov    eax,DWORD PTR [rbp-0x410]
  5ccc9d:	test   eax,eax
  5ccc9f:	jne    0x5cccb9
  5ccca1:	mov    eax,DWORD PTR [rbp-0x40c]
  5ccca7:	test   eax,eax
  5ccca9:	jne    0x5cccb9
  5cccab:	mov    eax,DWORD PTR [rbp-0x408]
  5cccb1:	test   eax,eax
  5cccb3:	je     0x5ccd69
  5cccb9:	cmp    QWORD PTR [rbp-0x340],0x0
  5cccc1:	je     0x5cccdd
  5cccc3:	mov    rax,QWORD PTR [rbp-0x340]
  5cccca:	add    rax,0x3a8
  5cccd0:	mov    esi,0x1
  5cccd5:	mov    rdi,rax
  5cccd8:	call   0x768666
  5cccdd:	cmp    QWORD PTR [rbp-0x720],0x0
  5ccce5:	je     0x5ccd01
  5ccce7:	mov    rax,QWORD PTR [rbp-0x720]
  5cccee:	mov    rdi,rax
  5cccf1:	call   0x4b9eee
  5cccf6:	test   eax,eax
  5cccf8:	je     0x5ccd01
  5cccfa:	mov    eax,0x1
  5cccff:	jmp    0x5ccd06
  5ccd01:	mov    eax,0x0
  5ccd06:	test   al,al
  5ccd08:	je     0x5ccd4a
  5ccd0a:	mov    rax,QWORD PTR [rbp-0x720]
  5ccd11:	mov    rdi,rax
  5ccd14:	call   0x5ffb94
  5ccd19:	mov    QWORD PTR [rbp-0x88],rax
  5ccd20:	cmp    QWORD PTR [rbp-0x88],0x0
  5ccd28:	je     0x5ccd4a
  5ccd2a:	mov    rax,QWORD PTR [rbp-0x88]
  5ccd31:	lea    rdx,[rax+0x5f00]
  5ccd38:	mov    rax,QWORD PTR [rbp-0x708]
  5ccd3f:	mov    rsi,rax
  5ccd42:	mov    rdi,rdx
  5ccd45:	call   0x500246
  5ccd4a:	cmp    QWORD PTR [rbp-0x340],0x0
  5ccd52:	je     0x5ccd69
  5ccd54:	mov    rax,QWORD PTR [rbp-0x340]
  5ccd5b:	add    rax,0x5f00
  5ccd61:	mov    rdi,rax
  5ccd64:	call   0x5002c4
  5ccd69:	cmp    DWORD PTR [rbp-0x2e0],0x0
  5ccd70:	je     0x5cce86
  5ccd76:	mov    DWORD PTR [rbp-0x648],0x12
  5ccd80:	mov    DWORD PTR [rbp-0x64c],0x0
  5ccd8a:	mov    rbx,QWORD PTR [rbp-0x720]
  5ccd91:	lea    rcx,[rbp-0x648]
  5ccd98:	lea    rdx,[rbp-0x64c]
  5ccd9f:	mov    rax,QWORD PTR [rbp-0x708]
  5ccda6:	mov    DWORD PTR [rsp+0x8],0x0
  5ccdae:	mov    QWORD PTR [rsp],0x0
  5ccdb6:	mov    r9,rbx
  5ccdb9:	mov    r8,rcx
  5ccdbc:	mov    rcx,rdx
  5ccdbf:	mov    rdx,rax
  5ccdc2:	mov    esi,0x64
  5ccdc7:	mov    rax,QWORD PTR [rip+0x18bfc1a]        # 0x1e8c9e8
  5ccdce:	lea    rdi,[rax+0x38]
  5ccdd2:	call   0x710f22
  5ccdd7:	test   eax,eax
  5ccdd9:	setne  al
  5ccddc:	test   al,al
  5ccdde:	je     0x5cce86
  5ccde4:	mov    WORD PTR [rbp-0x660],0x64
  5ccded:	mov    eax,DWORD PTR [rbp-0x64c]
  5ccdf3:	mov    DWORD PTR [rbp-0x65c],eax
  5ccdf9:	mov    ebx,DWORD PTR [rbp-0x648]
  5ccdff:	mov    rax,QWORD PTR [rbp-0x720]
  5cce06:	add    rax,0x1c0
  5cce0c:	mov    esi,0x120
  5cce11:	mov    rdi,rax
  5cce14:	call   0x60e6dc
  5cce19:	add    eax,0x10000
  5cce1e:	mov    edx,eax
  5cce20:	mov    rax,QWORD PTR [rbp-0x708]
  5cce27:	mov    eax,DWORD PTR [rax+0xc]
  5cce2a:	lea    rsi,[rbp-0x660]
  5cce31:	mov    DWORD PTR [rsp+0x30],0x0
  5cce39:	mov    DWORD PTR [rsp+0x28],0x0
  5cce41:	mov    ecx,DWORD PTR [rbp-0x32c]
  5cce47:	mov    DWORD PTR [rsp+0x20],ecx
  5cce4b:	mov    DWORD PTR [rsp+0x18],0x0
  5cce53:	mov    DWORD PTR [rsp+0x10],0x1
  5cce5b:	mov    DWORD PTR [rsp+0x8],0x1
  5cce63:	mov    DWORD PTR [rsp],ebx
  5cce66:	mov    r9d,0x1
  5cce6c:	mov    r8,rsi
  5cce6f:	mov    ecx,0x1
  5cce74:	mov    esi,eax
  5cce76:	mov    rax,QWORD PTR [rip+0x18bfb6b]        # 0x1e8c9e8
  5cce7d:	lea    rdi,[rax+0x38]
  5cce81:	call   0x70f3a4
  5cce86:	cmp    DWORD PTR [rbp-0x310],0x0
  5cce8d:	jle    0x5ccfcb
  5cce93:	mov    rax,QWORD PTR [rbp-0x720]
  5cce9a:	mov    edx,DWORD PTR [rbp-0x310]
  5ccea0:	mov    DWORD PTR [rax+0x1248],edx
  5ccea6:	mov    eax,DWORD PTR [rbp-0x430]
  5cceac:	mov    rdx,QWORD PTR [rbp-0x720]
  5cceb3:	add    rdx,0x1c0
  5cceba:	mov    esi,eax
  5ccebc:	mov    rdi,rdx
  5ccebf:	call   0x4d483a
  5ccec4:	cmp    eax,DWORD PTR [rbp-0x310]
  5cceca:	setl   al
  5ccecd:	test   al,al
  5ccecf:	je     0x5ccef5
  5cced1:	mov    eax,DWORD PTR [rbp-0x430]
  5cced7:	mov    rdx,QWORD PTR [rbp-0x720]
  5ccede:	add    rdx,0x1c0
  5ccee5:	mov    esi,eax
  5ccee7:	mov    rdi,rdx
  5cceea:	call   0x4d483a
  5cceef:	mov    DWORD PTR [rbp-0x310],eax
  5ccef5:	mov    eax,DWORD PTR [rbp-0x310]
  5ccefb:	mov    edx,eax
  5ccefd:	neg    edx
  5cceff:	mov    eax,DWORD PTR [rbp-0x430]
  5ccf05:	mov    rcx,QWORD PTR [rbp-0x720]
  5ccf0c:	lea    rbx,[rcx+0x1c0]
  5ccf13:	mov    ecx,0x1
  5ccf18:	mov    esi,eax
  5ccf1a:	mov    rdi,rbx
  5ccf1d:	call   0x60abe0
  5ccf22:	mov    rax,QWORD PTR [rbp-0x708]
  5ccf29:	mov    eax,DWORD PTR [rax+0xc]
  5ccf2c:	mov    rdx,QWORD PTR [rbp-0x720]
  5ccf33:	lea    rbx,[rdx+0x1240]
  5ccf3a:	mov    edx,DWORD PTR [rbp-0x310]
  5ccf40:	mov    ecx,0x0
  5ccf45:	mov    esi,eax
  5ccf47:	mov    rdi,rbx
  5ccf4a:	call   0x5e0a46
  5ccf4f:	mov    BYTE PTR [rbp-0x450],0x35
  5ccf56:	mov    rax,QWORD PTR [rbp-0x720]
  5ccf5d:	mov    rdi,rax
  5ccf60:	call   0x4b9eca
  5ccf65:	mov    DWORD PTR [rbp-0x44f],eax
  5ccf6b:	mov    eax,DWORD PTR [rbp-0x310]
  5ccf71:	mov    DWORD PTR [rbp-0x44b],eax
  5ccf77:	mov    rax,QWORD PTR [rbp-0x720]
  5ccf7e:	mov    rdi,rax
  5ccf81:	call   0x4b9eee
  5ccf86:	test   eax,eax
  5ccf88:	je     0x5ccf91
  5ccf8a:	mov    eax,0x0
  5ccf8f:	jmp    0x5ccf96
  5ccf91:	mov    eax,0x2
  5ccf96:	mov    BYTE PTR [rbp-0x447],al
  5ccf9c:	mov    rax,QWORD PTR [rbp-0x720]
  5ccfa3:	lea    rdx,[rbp-0x450]
  5ccfaa:	mov    r8d,0x64
  5ccfb0:	mov    ecx,0xa
  5ccfb5:	mov    rsi,rax
  5ccfb8:	mov    rax,QWORD PTR [rip+0x18bfa29]        # 0x1e8c9e8
  5ccfbf:	lea    rdi,[rax+0x2950]
  5ccfc6:	call   0x64844a
  5ccfcb:	mov    DWORD PTR [rbp-0x80],0x0
  5ccfd2:	jmp    0x5cd0a5
  5ccfd7:	mov    eax,DWORD PTR [rbp-0x80]
  5ccfda:	cdqe
  5ccfdc:	mov    eax,DWORD PTR [rbp+rax*4-0x420]
  5ccfe3:	test   eax,eax
  5ccfe5:	jle    0x5cd0a1
  5ccfeb:	mov    eax,DWORD PTR [rbp-0x80]
  5ccfee:	cdqe
  5ccff0:	mov    edx,DWORD PTR [rbp+rax*4-0x420]
  5ccff7:	mov    eax,DWORD PTR [rbp-0x80]
  5ccffa:	cdqe
  5ccffc:	mov    eax,DWORD PTR [rbp+rax*4-0x430]
  5cd003:	mov    rcx,QWORD PTR [rbp-0x720]
  5cd00a:	lea    rbx,[rcx+0x1c0]
  5cd011:	mov    ecx,0x1
  5cd016:	mov    esi,eax
  5cd018:	mov    rdi,rbx
  5cd01b:	call   0x60abe0
  5cd020:	mov    eax,DWORD PTR [rbp-0x80]
  5cd023:	cdqe
  5cd025:	mov    eax,DWORD PTR [rbp+rax*4-0x440]
  5cd02c:	mov    rdx,QWORD PTR [rbp-0x720]
  5cd033:	add    rdx,0x1c0
  5cd03a:	mov    esi,eax
  5cd03c:	mov    rdi,rdx
  5cd03f:	call   0x4d483a
  5cd044:	mov    DWORD PTR [rbp-0x7c],eax
  5cd047:	mov    eax,DWORD PTR [rbp-0x80]
  5cd04a:	cdqe
  5cd04c:	mov    eax,DWORD PTR [rbp+rax*4-0x430]
  5cd053:	mov    rdx,QWORD PTR [rbp-0x720]
  5cd05a:	add    rdx,0x1c0
  5cd061:	mov    esi,eax
  5cd063:	mov    rdi,rdx
  5cd066:	call   0x4d483a
  5cd06b:	cmp    eax,DWORD PTR [rbp-0x7c]
  5cd06e:	setg   al
  5cd071:	test   al,al
  5cd073:	je     0x5cd0a1
  5cd075:	mov    eax,DWORD PTR [rbp-0x80]
  5cd078:	cdqe
  5cd07a:	mov    eax,DWORD PTR [rbp+rax*4-0x430]
  5cd081:	mov    rdx,QWORD PTR [rbp-0x720]
  5cd088:	lea    rbx,[rdx+0x1c0]
  5cd08f:	mov    edx,DWORD PTR [rbp-0x7c]
  5cd092:	mov    ecx,0x0
  5cd097:	mov    esi,eax
  5cd099:	mov    rdi,rbx
  5cd09c:	call   0x60abe0
  5cd0a1:	add    DWORD PTR [rbp-0x80],0x1
  5cd0a5:	cmp    DWORD PTR [rbp-0x80],0x2
  5cd0a9:	setle  al
  5cd0ac:	test   al,al
  5cd0ae:	jne    0x5ccfd7
  5cd0b4:	cmp    DWORD PTR [rbp-0x300],0x0
  5cd0bb:	je     0x5cd16c
  5cd0c1:	mov    rax,QWORD PTR [rbp-0x708]
  5cd0c8:	add    rax,0x1c0
  5cd0ce:	mov    esi,0xfb
  5cd0d3:	mov    rdi,rax
  5cd0d6:	call   0x4d483a
  5cd0db:	mov    DWORD PTR [rbp-0x78],eax
  5cd0de:	mov    DWORD PTR [rbp-0x74],0x0
  5cd0e5:	mov    eax,DWORD PTR [rbp-0x74]
  5cd0e8:	mov    edx,DWORD PTR [rbp-0x78]
  5cd0eb:	mov    ecx,edx
  5cd0ed:	sub    ecx,eax
  5cd0ef:	mov    eax,ecx
  5cd0f1:	mov    DWORD PTR [rbp-0x370],eax
  5cd0f7:	mov    DWORD PTR [rbp-0x36c],0x64
  5cd101:	lea    rdx,[rbp-0x370]
  5cd108:	lea    rax,[rbp-0x36c]
  5cd10f:	mov    rsi,rdx
  5cd112:	mov    rdi,rax
  5cd115:	call   0x5d816b
  5cd11a:	mov    rdx,rax
  5cd11d:	mov    DWORD PTR [rbp-0x368],0x0
  5cd127:	lea    rax,[rbp-0x368]
  5cd12e:	mov    rsi,rdx
  5cd131:	mov    rdi,rax
  5cd134:	call   0x4a2a40
  5cd139:	mov    eax,DWORD PTR [rax]
  5cd13b:	mov    DWORD PTR [rbp-0x78],eax
  5cd13e:	mov    eax,0x64
  5cd143:	sub    eax,DWORD PTR [rbp-0x78]
  5cd146:	mov    ecx,eax
  5cd148:	imul   ecx,DWORD PTR [rbp-0x300]
  5cd14f:	mov    edx,0x51eb851f
  5cd154:	mov    eax,ecx
  5cd156:	imul   edx
  5cd158:	sar    edx,0x5
  5cd15b:	mov    eax,ecx
  5cd15d:	sar    eax,0x1f
  5cd160:	mov    ecx,edx
  5cd162:	sub    ecx,eax
  5cd164:	mov    eax,ecx
  5cd166:	mov    DWORD PTR [rbp-0x300],eax
  5cd16c:	cmp    DWORD PTR [rbp-0x304],0x0
  5cd173:	je     0x5cd224
  5cd179:	mov    rax,QWORD PTR [rbp-0x708]
  5cd180:	add    rax,0x1c0
  5cd186:	mov    esi,0xfc
  5cd18b:	mov    rdi,rax
  5cd18e:	call   0x4d483a
  5cd193:	mov    DWORD PTR [rbp-0x70],eax
  5cd196:	mov    DWORD PTR [rbp-0x6c],0x0
  5cd19d:	mov    eax,DWORD PTR [rbp-0x6c]
  5cd1a0:	mov    edx,DWORD PTR [rbp-0x70]
  5cd1a3:	mov    ebx,edx
  5cd1a5:	sub    ebx,eax
  5cd1a7:	mov    eax,ebx
  5cd1a9:	mov    DWORD PTR [rbp-0x364],eax
  5cd1af:	mov    DWORD PTR [rbp-0x360],0x64
  5cd1b9:	lea    rdx,[rbp-0x364]
  5cd1c0:	lea    rax,[rbp-0x360]
  5cd1c7:	mov    rsi,rdx
  5cd1ca:	mov    rdi,rax
  5cd1cd:	call   0x5d816b
  5cd1d2:	mov    rdx,rax
  5cd1d5:	mov    DWORD PTR [rbp-0x35c],0x0
  5cd1df:	lea    rax,[rbp-0x35c]
  5cd1e6:	mov    rsi,rdx
  5cd1e9:	mov    rdi,rax
  5cd1ec:	call   0x4a2a40
  5cd1f1:	mov    eax,DWORD PTR [rax]
  5cd1f3:	mov    DWORD PTR [rbp-0x70],eax
  5cd1f6:	mov    eax,0x64
  5cd1fb:	sub    eax,DWORD PTR [rbp-0x70]
  5cd1fe:	mov    ecx,eax
  5cd200:	imul   ecx,DWORD PTR [rbp-0x304]
  5cd207:	mov    edx,0x51eb851f
  5cd20c:	mov    eax,ecx
  5cd20e:	imul   edx
  5cd210:	sar    edx,0x5
  5cd213:	mov    eax,ecx
  5cd215:	sar    eax,0x1f
  5cd218:	mov    ecx,edx
  5cd21a:	sub    ecx,eax
  5cd21c:	mov    eax,ecx
  5cd21e:	mov    DWORD PTR [rbp-0x304],eax
  5cd224:	add    DWORD PTR [rbp-0x2f4],0x19
  5cd22b:	mov    rax,QWORD PTR [rbp-0x720]
  5cd232:	add    rax,0x1c0
  5cd238:	mov    esi,0x104
  5cd23d:	mov    rdi,rax
  5cd240:	call   0x4d483a
  5cd245:	add    DWORD PTR [rbp-0x2f4],eax
  5cd24b:	cmp    DWORD PTR [rbp-0x2f4],0x0
  5cd252:	je     0x5cd2ed
  5cd258:	mov    DWORD PTR [rbp-0x68],0x0
  5cd25f:	mov    DWORD PTR [rbp-0x64],0x0
  5cd266:	mov    eax,DWORD PTR [rbp-0x64]
  5cd269:	mov    edx,DWORD PTR [rbp-0x68]
  5cd26c:	mov    ebx,edx
  5cd26e:	sub    ebx,eax
  5cd270:	mov    eax,ebx
  5cd272:	mov    DWORD PTR [rbp-0x358],eax
  5cd278:	mov    DWORD PTR [rbp-0x354],0x64
  5cd282:	lea    rdx,[rbp-0x358]
  5cd289:	lea    rax,[rbp-0x354]
  5cd290:	mov    rsi,rdx
  5cd293:	mov    rdi,rax
  5cd296:	call   0x5d816b
  5cd29b:	mov    rdx,rax
  5cd29e:	mov    DWORD PTR [rbp-0x350],0x0
  5cd2a8:	lea    rax,[rbp-0x350]
  5cd2af:	mov    rsi,rdx
  5cd2b2:	mov    rdi,rax
  5cd2b5:	call   0x4a2a40
  5cd2ba:	mov    eax,DWORD PTR [rax]
  5cd2bc:	mov    DWORD PTR [rbp-0x68],eax
  5cd2bf:	mov    eax,0x64
  5cd2c4:	sub    eax,DWORD PTR [rbp-0x68]
  5cd2c7:	mov    ecx,eax
  5cd2c9:	imul   ecx,DWORD PTR [rbp-0x2f4]
  5cd2d0:	mov    edx,0x51eb851f
  5cd2d5:	mov    eax,ecx
  5cd2d7:	imul   edx
  5cd2d9:	sar    edx,0x5
  5cd2dc:	mov    eax,ecx
  5cd2de:	sar    eax,0x1f
  5cd2e1:	mov    ecx,edx
  5cd2e3:	sub    ecx,eax
  5cd2e5:	mov    eax,ecx
  5cd2e7:	mov    DWORD PTR [rbp-0x2f4],eax
  5cd2ed:	mov    eax,DWORD PTR [rbp-0x410]
  5cd2f3:	test   eax,eax
  5cd2f5:	je     0x5cdade
  5cd2fb:	mov    rax,QWORD PTR [rbp-0x708]
  5cd302:	add    rax,0x14d8
  5cd308:	mov    esi,0x1
  5cd30d:	mov    rdi,rax
  5cd310:	call   0x5d7150
  5cd315:	mov    DWORD PTR [rbp-0x60],eax
  5cd318:	cmp    DWORD PTR [rbp-0x60],0x0
  5cd31c:	jle    0x5cd601
  5cd322:	mov    BYTE PTR [rbp-0x59],0x1
  5cd326:	mov    rax,QWORD PTR [rbp-0x708]
  5cd32d:	mov    eax,DWORD PTR [rax+0x140]
  5cd333:	cmp    eax,0x7
  5cd336:	jne    0x5cd37f
  5cd338:	mov    rax,QWORD PTR [rbp-0x708]
  5cd33f:	mov    rdi,rax
  5cd342:	call   0x5d74f8
  5cd347:	mov    QWORD PTR [rbp-0x50],rax
  5cd34b:	cmp    QWORD PTR [rbp-0x50],0x0
  5cd350:	jne    0x5cd356
  5cd352:	mov    BYTE PTR [rbp-0x59],0x0
  5cd356:	mov    rax,QWORD PTR [rbp-0x50]
  5cd35a:	mov    rax,QWORD PTR [rax]
  5cd35d:	add    rax,0x10
  5cd361:	mov    rax,QWORD PTR [rax]
  5cd364:	mov    rdx,QWORD PTR [rbp-0x50]
  5cd368:	mov    esi,0x4
  5cd36d:	mov    rdi,rdx
  5cd370:	call   rax
  5cd372:	test   eax,eax
  5cd374:	setne  al
  5cd377:	test   al,al
  5cd379:	je     0x5cd37f
  5cd37b:	mov    BYTE PTR [rbp-0x59],0x0
  5cd37f:	mov    rax,QWORD PTR [rbp-0x708]
  5cd386:	add    rax,0x14d8
  5cd38c:	mov    esi,0x1
  5cd391:	mov    rdi,rax
  5cd394:	call   0x5d7130
  5cd399:	mov    edx,eax
  5cd39b:	mov    eax,DWORD PTR [rbp-0x60]
  5cd39e:	mov    r8d,0xffffffff
  5cd3a4:	mov    ecx,0x0
  5cd3a9:	mov    esi,eax
  5cd3ab:	mov    rax,QWORD PTR [rip+0x18c056e]        # 0x1e8d920
  5cd3b2:	mov    rdi,rax
  5cd3b5:	call   0x6c0140
  5cd3ba:	mov    QWORD PTR [rbp-0x58],rax
  5cd3be:	cmp    QWORD PTR [rbp-0x58],0x0
  5cd3c3:	jne    0x5cd3ce
  5cd3c5:	mov    BYTE PTR [rbp-0x59],0x0
  5cd3c9:	jmp    0x5cd47b
  5cd3ce:	mov    rax,QWORD PTR [rbp-0x708]
  5cd3d5:	lea    rdx,[rbp-0x66c]
  5cd3dc:	lea    rcx,[rbp-0x664]
  5cd3e3:	mov    rsi,rcx
  5cd3e6:	mov    rdi,rax
  5cd3e9:	call   0x5ffc8a
  5cd3ee:	mov    rax,QWORD PTR [rbp-0x720]
  5cd3f5:	lea    rdx,[rbp-0x670]
  5cd3fc:	lea    rcx,[rbp-0x668]
  5cd403:	mov    rsi,rcx
  5cd406:	mov    rdi,rax
  5cd409:	call   0x5ffc8a
  5cd40e:	mov    rax,QWORD PTR [rbp-0x58]
  5cd412:	mov    rax,QWORD PTR [rax]
  5cd415:	add    rax,0x20
  5cd419:	mov    rbx,QWORD PTR [rax]
  5cd41c:	mov    rax,QWORD PTR [rbp-0x708]
  5cd423:	add    rax,0x14d8
  5cd429:	mov    esi,0x1
  5cd42e:	mov    rdi,rax
  5cd431:	call   0x5d7130
  5cd436:	mov    edx,eax
  5cd438:	mov    rcx,QWORD PTR [rbp-0x708]
  5cd43f:	mov    rax,QWORD PTR [rbp-0x58]
  5cd443:	mov    esi,0x3
  5cd448:	mov    rdi,rax
  5cd44b:	call   rbx
  5cd44d:	mov    ebx,eax
  5cd44f:	mov    ecx,DWORD PTR [rbp-0x670]
  5cd455:	mov    edx,DWORD PTR [rbp-0x668]
  5cd45b:	mov    esi,DWORD PTR [rbp-0x66c]
  5cd461:	mov    eax,DWORD PTR [rbp-0x664]
  5cd467:	mov    edi,eax
  5cd469:	call   0x506118
  5cd46e:	cmp    ebx,eax
  5cd470:	setl   al
  5cd473:	test   al,al
  5cd475:	je     0x5cd47b
  5cd477:	mov    BYTE PTR [rbp-0x59],0x0
  5cd47b:	cmp    BYTE PTR [rbp-0x59],0x0
  5cd47f:	je     0x5cd601
  5cd485:	mov    rax,QWORD PTR [rbp-0x708]
  5cd48c:	add    rax,0x1c0
  5cd492:	mov    esi,0xbf
  5cd497:	mov    rdi,rax
  5cd49a:	call   0x4d483a
  5cd49f:	mov    DWORD PTR [rbp-0x44],eax
  5cd4a2:	mov    eax,DWORD PTR [rbp-0x44]
  5cd4a5:	mov    edi,eax
  5cd4a7:	call   0x4d4a00
  5cd4ac:	test   eax,eax
  5cd4ae:	setne  al
  5cd4b1:	test   al,al
  5cd4b3:	je     0x5cd601
  5cd4b9:	mov    rax,QWORD PTR [rbp-0x708]
  5cd4c0:	mov    rdi,rax
  5cd4c3:	call   0x4b9eee
  5cd4c8:	test   eax,eax
  5cd4ca:	setne  al
  5cd4cd:	test   al,al
  5cd4cf:	je     0x5cd58d
  5cd4d5:	mov    rax,QWORD PTR [rbp-0x708]
  5cd4dc:	mov    rdi,rax
  5cd4df:	call   0x5ffb94
  5cd4e4:	mov    QWORD PTR [rbp-0x40],rax
  5cd4e8:	cmp    QWORD PTR [rbp-0x40],0x0
  5cd4ed:	je     0x5cdbdd
  5cd4f3:	mov    rax,QWORD PTR [rbp-0x40]
  5cd4f7:	mov    ebx,DWORD PTR [rax+0x5b20]
  5cd4fd:	mov    rax,QWORD PTR [rbp-0x708]
  5cd504:	mov    rdi,rax
  5cd507:	call   0x4b9eca
  5cd50c:	cmp    ebx,eax
  5cd50e:	setne  al
  5cd511:	test   al,al
  5cd513:	je     0x5cdbe0
  5cd519:	mov    rax,QWORD PTR [rbp-0x708]
  5cd520:	add    rax,0x14d8
  5cd526:	mov    esi,0x1
  5cd52b:	mov    rdi,rax
  5cd52e:	call   0x5d7130
  5cd533:	shl    eax,0x18
  5cd536:	mov    ebx,eax
  5cd538:	add    ebx,DWORD PTR [rbp-0x60]
  5cd53b:	mov    rax,QWORD PTR [rbp-0x720]
  5cd542:	mov    rdi,rax
  5cd545:	call   0x4b9eca
  5cd54a:	mov    edx,eax
  5cd54c:	mov    rax,QWORD PTR [rbp-0x708]
  5cd553:	mov    DWORD PTR [rsp+0x8],0x0
  5cd55b:	mov    DWORD PTR [rsp],0x0
  5cd562:	mov    r9d,ebx
  5cd565:	mov    r8d,edx
  5cd568:	mov    ecx,0xffffffff
  5cd56d:	mov    edx,0x5
  5cd572:	mov    rsi,rax
  5cd575:	mov    rax,QWORD PTR [rip+0x18bf46c]        # 0x1e8c9e8
  5cd57c:	lea    rdi,[rax+0x2950]
  5cd583:	call   0x64935a
  5cd588:	jmp    0x5cdbea
  5cd58d:	mov    rax,QWORD PTR [rbp-0x708]
  5cd594:	add    rax,0x14d8
  5cd59a:	mov    esi,0x1
  5cd59f:	mov    rdi,rax
  5cd5a2:	call   0x5d7130
  5cd5a7:	shl    eax,0x18
  5cd5aa:	mov    ebx,eax
  5cd5ac:	add    ebx,DWORD PTR [rbp-0x60]
  5cd5af:	mov    rax,QWORD PTR [rbp-0x720]
  5cd5b6:	mov    rdi,rax
  5cd5b9:	call   0x4b9eca
  5cd5be:	mov    edx,eax
  5cd5c0:	mov    rax,QWORD PTR [rbp-0x708]
  5cd5c7:	mov    DWORD PTR [rsp+0x8],0x0
  5cd5cf:	mov    DWORD PTR [rsp],0x0
  5cd5d6:	mov    r9d,ebx
  5cd5d9:	mov    r8d,edx
  5cd5dc:	mov    ecx,0xffffffff
  5cd5e1:	mov    edx,0x5
  5cd5e6:	mov    rsi,rax
  5cd5e9:	mov    rax,QWORD PTR [rip+0x18bf3f8]        # 0x1e8c9e8
  5cd5f0:	lea    rdi,[rax+0x2950]
  5cd5f7:	call   0x64935a
  5cd5fc:	jmp    0x5cdbea
  5cd601:	mov    rax,QWORD PTR [rbp-0x708]
  5cd608:	mov    eax,DWORD PTR [rax+0x140]
  5cd60e:	cmp    eax,0x7
  5cd611:	jne    0x5cd81f
  5cd617:	mov    rax,QWORD PTR [rbp-0x708]
  5cd61e:	mov    rdi,rax
  5cd621:	call   0x5d74f8
  5cd626:	mov    QWORD PTR [rbp-0x38],rax
  5cd62a:	cmp    QWORD PTR [rbp-0x38],0x0
  5cd62f:	je     0x5cd8d7
  5cd635:	mov    rax,QWORD PTR [rbp-0x38]
  5cd639:	mov    rax,QWORD PTR [rax]
  5cd63c:	add    rax,0x18
  5cd640:	mov    rax,QWORD PTR [rax]
  5cd643:	mov    rdx,QWORD PTR [rbp-0x708]
  5cd64a:	movzx  edx,BYTE PTR [rdx+0x138a]
  5cd651:	movsx  edx,dl
  5cd654:	mov    rcx,QWORD PTR [rbp-0x38]
  5cd658:	mov    esi,0x2
  5cd65d:	mov    rdi,rcx
  5cd660:	call   rax
  5cd662:	mov    ebx,eax
  5cd664:	mov    rax,QWORD PTR [rbp-0x708]
  5cd66b:	add    rax,0x1c0
  5cd671:	mov    esi,0xb7
  5cd676:	mov    rdi,rax
  5cd679:	call   0x4d483a
  5cd67e:	sub    ebx,eax
  5cd680:	mov    rax,QWORD PTR [rbp-0x720]
  5cd687:	add    rax,0x1c0
  5cd68d:	mov    esi,0x103
  5cd692:	mov    rdi,rax
  5cd695:	call   0x4d483a
  5cd69a:	lea    eax,[rbx+rax*1]
  5cd69d:	add    eax,DWORD PTR [rbp-0x2e8]
  5cd6a3:	mov    DWORD PTR [rbp-0x2c],eax
  5cd6a6:	cmp    DWORD PTR [rbp-0x2c],0x0
  5cd6aa:	jns    0x5cd6b3
  5cd6ac:	mov    DWORD PTR [rbp-0x2c],0x0
  5cd6b3:	cmp    DWORD PTR [rbp-0x2c],0x64
  5cd6b7:	jle    0x5cd6c0
  5cd6b9:	mov    DWORD PTR [rbp-0x2c],0x64
  5cd6c0:	mov    eax,DWORD PTR [rbp-0x2c]
  5cd6c3:	mov    edi,eax
  5cd6c5:	call   0x4d4a00
  5cd6ca:	test   eax,eax
  5cd6cc:	setne  al
  5cd6cf:	test   al,al
  5cd6d1:	je     0x5cd719
  5cd6d3:	mov    rax,QWORD PTR [rbp-0x708]
  5cd6da:	movzx  eax,WORD PTR [rax+0x1388]
  5cd6e1:	movsx  rax,ax
  5cd6e5:	mov    rdx,rax
  5cd6e8:	mov    rax,QWORD PTR [rbp-0x708]
  5cd6ef:	mov    DWORD PTR [rsp],0x0
  5cd6f6:	mov    r9d,0x1
  5cd6fc:	mov    r8d,0x0
  5cd702:	mov    ecx,0x0
  5cd707:	mov    esi,0x8
  5cd70c:	mov    rdi,rax
  5cd70f:	call   0x5ab1b0
  5cd714:	jmp    0x5cd8d7
  5cd719:	cmp    DWORD PTR [rbp-0x304],0x0
  5cd720:	je     0x5cd743
  5cd722:	cmp    DWORD PTR [rbp-0x2fc],0x0
  5cd729:	je     0x5cd743
  5cd72b:	mov    eax,DWORD PTR [rbp-0x304]
  5cd731:	mov    edi,eax
  5cd733:	call   0x4d4a00
  5cd738:	test   eax,eax
  5cd73a:	je     0x5cd743
  5cd73c:	mov    eax,0x1
  5cd741:	jmp    0x5cd748
  5cd743:	mov    eax,0x0
  5cd748:	test   al,al
  5cd74a:	je     0x5cd79f
  5cd74c:	mov    rax,QWORD PTR [rbp-0x708]
  5cd753:	movzx  eax,BYTE PTR [rax+0x95]
  5cd75a:	movsx  edx,al
  5cd75d:	mov    ecx,DWORD PTR [rbp-0x2fc]
  5cd763:	mov    rax,QWORD PTR [rbp-0x708]
  5cd76a:	mov    DWORD PTR [rsp+0x10],0x0
  5cd772:	mov    DWORD PTR [rsp+0x8],0x0
  5cd77a:	mov    DWORD PTR [rsp],0x0
  5cd781:	mov    r9d,0x0
  5cd787:	mov    r8d,0x0
  5cd78d:	mov    esi,0xa
  5cd792:	mov    rdi,rax
  5cd795:	call   0x5aca52
  5cd79a:	jmp    0x5cd8d7
  5cd79f:	cmp    DWORD PTR [rbp-0x300],0x0
  5cd7a6:	je     0x5cd7c0
  5cd7a8:	mov    eax,DWORD PTR [rbp-0x300]
  5cd7ae:	mov    edi,eax
  5cd7b0:	call   0x4d4a00
  5cd7b5:	test   eax,eax
  5cd7b7:	je     0x5cd7c0
  5cd7b9:	mov    eax,0x1
  5cd7be:	jmp    0x5cd7c5
  5cd7c0:	mov    eax,0x0
  5cd7c5:	test   al,al
  5cd7c7:	je     0x5cdbe3
  5cd7cd:	mov    rax,QWORD PTR [rbp-0x708]
  5cd7d4:	movzx  eax,BYTE PTR [rax+0x95]
  5cd7db:	movsx  edx,al
  5cd7de:	mov    rax,QWORD PTR [rbp-0x708]
  5cd7e5:	mov    DWORD PTR [rsp+0x10],0x0
  5cd7ed:	mov    DWORD PTR [rsp+0x8],0x0
  5cd7f5:	mov    DWORD PTR [rsp],0x0
  5cd7fc:	mov    r9d,0x0
  5cd802:	mov    r8d,0x0
  5cd808:	mov    ecx,0x12
  5cd80d:	mov    esi,0xb
  5cd812:	mov    rdi,rax
  5cd815:	call   0x5aca52
  5cd81a:	jmp    0x5cd8d7
  5cd81f:	mov    rax,QWORD PTR [rbp-0x708]
  5cd826:	mov    eax,DWORD PTR [rax+0x140]
  5cd82c:	cmp    eax,0x15
  5cd82f:	jne    0x5cd8b6
  5cd835:	mov    edi,0x21
  5cd83a:	call   0x4d4a00
  5cd83f:	test   eax,eax
  5cd841:	setne  al
  5cd844:	test   al,al
  5cd846:	je     0x5cdbe6
  5cd84c:	mov    rax,QWORD PTR [rbp-0x708]
  5cd853:	mov    rdi,rax
  5cd856:	call   0x5ffb94
  5cd85b:	mov    QWORD PTR [rbp-0x28],rax
  5cd85f:	cmp    QWORD PTR [rbp-0x28],0x0
  5cd864:	je     0x5cd8d7
  5cd866:	mov    rax,QWORD PTR [rbp-0x708]
  5cd86d:	movzx  eax,BYTE PTR [rax+0x95]
  5cd874:	movsx  edx,al
  5cd877:	mov    ecx,DWORD PTR [rbp-0x2fc]
  5cd87d:	mov    rax,QWORD PTR [rbp-0x708]
  5cd884:	mov    DWORD PTR [rsp+0x10],0x0
  5cd88c:	mov    DWORD PTR [rsp+0x8],0x0
  5cd894:	mov    DWORD PTR [rsp],0x0
  5cd89b:	mov    r9d,0x0
  5cd8a1:	mov    r8d,0x0
  5cd8a7:	mov    esi,0xa
  5cd8ac:	mov    rdi,rax
  5cd8af:	call   0x5aca52
  5cd8b4:	jmp    0x5cd8d7
  5cd8b6:	mov    rax,QWORD PTR [rbp-0x708]
  5cd8bd:	mov    esi,0x1
  5cd8c2:	mov    rdi,rax
  5cd8c5:	call   0x4d48e2
  5cd8ca:	test   eax,eax
  5cd8cc:	setne  al
  5cd8cf:	test   al,al
  5cd8d1:	jne    0x5cdbe9
  5cd8d7:	mov    rax,QWORD PTR [rbp-0x708]
  5cd8de:	mov    eax,DWORD PTR [rax+0x140]
  5cd8e4:	cmp    eax,0x2
  5cd8e7:	je     0x5cdbea
  5cd8ed:	cmp    DWORD PTR [rbp-0x304],0x0
  5cd8f4:	je     0x5cd917
  5cd8f6:	cmp    DWORD PTR [rbp-0x2fc],0x0
  5cd8fd:	je     0x5cd917
  5cd8ff:	mov    eax,DWORD PTR [rbp-0x304]
  5cd905:	mov    edi,eax
  5cd907:	call   0x4d4a00
  5cd90c:	test   eax,eax
  5cd90e:	je     0x5cd917
  5cd910:	mov    eax,0x1
  5cd915:	jmp    0x5cd91c
  5cd917:	mov    eax,0x0
  5cd91c:	test   al,al
  5cd91e:	je     0x5cd973
  5cd920:	mov    rax,QWORD PTR [rbp-0x708]
  5cd927:	movzx  eax,BYTE PTR [rax+0x95]
  5cd92e:	movsx  edx,al
  5cd931:	mov    ecx,DWORD PTR [rbp-0x2fc]
  5cd937:	mov    rax,QWORD PTR [rbp-0x708]
  5cd93e:	mov    DWORD PTR [rsp+0x10],0x0
  5cd946:	mov    DWORD PTR [rsp+0x8],0x0
  5cd94e:	mov    DWORD PTR [rsp],0x0
  5cd955:	mov    r9d,0x0
  5cd95b:	mov    r8d,0x0
  5cd961:	mov    esi,0xa
  5cd966:	mov    rdi,rax
  5cd969:	call   0x5aca52
  5cd96e:	jmp    0x5cdbea
  5cd973:	cmp    DWORD PTR [rbp-0x300],0x0
  5cd97a:	je     0x5cd994
  5cd97c:	mov    eax,DWORD PTR [rbp-0x300]
  5cd982:	mov    edi,eax
  5cd984:	call   0x4d4a00
  5cd989:	test   eax,eax
  5cd98b:	je     0x5cd994
  5cd98d:	mov    eax,0x1
  5cd992:	jmp    0x5cd999
  5cd994:	mov    eax,0x0
  5cd999:	test   al,al
  5cd99b:	je     0x5cd9ef
  5cd99d:	mov    rax,QWORD PTR [rbp-0x708]
  5cd9a4:	movzx  eax,BYTE PTR [rax+0x95]
  5cd9ab:	movsx  edx,al
  5cd9ae:	mov    rax,QWORD PTR [rbp-0x708]
  5cd9b5:	mov    DWORD PTR [rsp+0x10],0x0
  5cd9bd:	mov    DWORD PTR [rsp+0x8],0x0
  5cd9c5:	mov    DWORD PTR [rsp],0x0
  5cd9cc:	mov    r9d,0x0
  5cd9d2:	mov    r8d,0x0
  5cd9d8:	mov    ecx,0x12
  5cd9dd:	mov    esi,0xb
  5cd9e2:	mov    rdi,rax
  5cd9e5:	call   0x5aca52
  5cd9ea:	jmp    0x5cdbea
  5cd9ef:	mov    rax,QWORD PTR [rbp-0x718]
  5cd9f6:	mov    rax,QWORD PTR [rax]
  5cd9f9:	add    rax,0x10
  5cd9fd:	mov    rax,QWORD PTR [rax]
  5cda00:	mov    rdx,QWORD PTR [rbp-0x718]
  5cda07:	mov    esi,0xf
  5cda0c:	mov    rdi,rdx
  5cda0f:	call   rax
  5cda11:	test   eax,eax
  5cda13:	je     0x5cda6c
  5cda15:	mov    rax,QWORD PTR [rbp-0x720]
  5cda1c:	add    rax,0x1c0
  5cda22:	mov    esi,0x104
  5cda27:	mov    rdi,rax
  5cda2a:	call   0x4d483a
  5cda2f:	add    eax,0x19
  5cda32:	mov    ebx,eax
  5cda34:	add    ebx,DWORD PTR [rbp-0x2e4]
  5cda3a:	mov    rax,QWORD PTR [rbp-0x708]
  5cda41:	add    rax,0x1c0
  5cda47:	mov    esi,0x1c5
  5cda4c:	mov    rdi,rax
  5cda4f:	call   0x4d483a
  5cda54:	mov    edx,ebx
  5cda56:	sub    edx,eax
  5cda58:	mov    eax,edx
  5cda5a:	mov    edi,eax
  5cda5c:	call   0x4d4a00
  5cda61:	test   eax,eax
  5cda63:	je     0x5cda6c
  5cda65:	mov    eax,0x1
  5cda6a:	jmp    0x5cda71
  5cda6c:	mov    eax,0x0
  5cda71:	test   al,al
  5cda73:	je     0x5cdbea
  5cda79:	mov    rax,QWORD PTR [rbp-0x708]
  5cda80:	add    rax,0x1c0
  5cda86:	mov    esi,0xba
  5cda8b:	mov    rdi,rax
  5cda8e:	call   0x4d483a
  5cda93:	mov    edx,DWORD PTR [rbp-0x2f0]
  5cda99:	sub    edx,eax
  5cda9b:	mov    rax,QWORD PTR [rbp-0x708]
  5cdaa2:	mov    DWORD PTR [rsp+0x10],0x0
  5cdaaa:	mov    DWORD PTR [rsp+0x8],0x0
  5cdab2:	mov    DWORD PTR [rsp],0x0
  5cdab9:	mov    r9d,0x0
  5cdabf:	mov    r8d,0x0
  5cdac5:	mov    ecx,edx
  5cdac7:	mov    edx,0x0
  5cdacc:	mov    esi,0x5
  5cdad1:	mov    rdi,rax
  5cdad4:	call   0x5aca52
  5cdad9:	jmp    0x5cdbea
  5cdade:	cmp    DWORD PTR [rbp-0x304],0x0
  5cdae5:	je     0x5cdb08
  5cdae7:	cmp    DWORD PTR [rbp-0x2fc],0x0
  5cdaee:	je     0x5cdb08
  5cdaf0:	mov    eax,DWORD PTR [rbp-0x304]
  5cdaf6:	mov    edi,eax
  5cdaf8:	call   0x4d4a00
  5cdafd:	test   eax,eax
  5cdaff:	je     0x5cdb08
  5cdb01:	mov    eax,0x1
  5cdb06:	jmp    0x5cdb0d
  5cdb08:	mov    eax,0x0
  5cdb0d:	test   al,al
  5cdb0f:	je     0x5cdb64
  5cdb11:	mov    rax,QWORD PTR [rbp-0x708]
  5cdb18:	movzx  eax,BYTE PTR [rax+0x95]
  5cdb1f:	movsx  edx,al
  5cdb22:	mov    ecx,DWORD PTR [rbp-0x2fc]
  5cdb28:	mov    rax,QWORD PTR [rbp-0x708]
  5cdb2f:	mov    DWORD PTR [rsp+0x10],0x0
  5cdb37:	mov    DWORD PTR [rsp+0x8],0x0
  5cdb3f:	mov    DWORD PTR [rsp],0x0
  5cdb46:	mov    r9d,0x0
  5cdb4c:	mov    r8d,0x0
  5cdb52:	mov    esi,0xa
  5cdb57:	mov    rdi,rax
  5cdb5a:	call   0x5aca52
  5cdb5f:	jmp    0x5cdbea
  5cdb64:	cmp    DWORD PTR [rbp-0x300],0x0
  5cdb6b:	je     0x5cdb85
  5cdb6d:	mov    eax,DWORD PTR [rbp-0x300]
  5cdb73:	mov    edi,eax
  5cdb75:	call   0x4d4a00
  5cdb7a:	test   eax,eax
  5cdb7c:	je     0x5cdb85
  5cdb7e:	mov    eax,0x1
  5cdb83:	jmp    0x5cdb8a
  5cdb85:	mov    eax,0x0
  5cdb8a:	test   al,al
  5cdb8c:	je     0x5cdbea
  5cdb8e:	mov    rax,QWORD PTR [rbp-0x708]
  5cdb95:	movzx  eax,BYTE PTR [rax+0x95]
  5cdb9c:	movsx  edx,al
  5cdb9f:	mov    rax,QWORD PTR [rbp-0x708]
  5cdba6:	mov    DWORD PTR [rsp+0x10],0x0
  5cdbae:	mov    DWORD PTR [rsp+0x8],0x0
  5cdbb6:	mov    DWORD PTR [rsp],0x0
  5cdbbd:	mov    r9d,0x0
  5cdbc3:	mov    r8d,0x0
  5cdbc9:	mov    ecx,0x12
  5cdbce:	mov    esi,0xb
  5cdbd3:	mov    rdi,rax
  5cdbd6:	call   0x5aca52
  5cdbdb:	jmp    0x5cdbea
  5cdbdd:	nop
  5cdbde:	jmp    0x5cdbea
  5cdbe0:	nop
  5cdbe1:	jmp    0x5cdbea
  5cdbe3:	nop
  5cdbe4:	jmp    0x5cdbea
  5cdbe6:	nop
  5cdbe7:	jmp    0x5cdbea
  5cdbe9:	nop
  5cdbea:	add    rsp,0x788
  5cdbf1:	pop    rbx
  5cdbf2:	pop    r12
  5cdbf4:	pop    r13
  5cdbf6:	leave
  5cdbf7:	ret


# ARCHIVE ENTRY: evidence/function-5cf79c.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000005cf79c <.data+0x1cf79c>:
  5cf79c:	push   rbp
  5cf79d:	mov    rbp,rsp
  5cf7a0:	push   r13
  5cf7a2:	push   r12
  5cf7a4:	push   rbx
  5cf7a5:	sub    rsp,0x38
  5cf7a9:	mov    QWORD PTR [rbp-0x38],rdi
  5cf7ad:	mov    QWORD PTR [rbp-0x40],rsi
  5cf7b1:	mov    QWORD PTR [rbp-0x48],rdx
  5cf7b5:	lea    rax,[rip+0x1eb1f6c]        # 0x2481728
  5cf7bc:	movzx  eax,BYTE PTR [rax]
  5cf7bf:	test   al,al
  5cf7c1:	jne    0x5cf827
  5cf7c3:	lea    rdi,[rip+0x1eb1f5e]        # 0x2481728
  5cf7ca:	call   0x44b2f8
  5cf7cf:	test   eax,eax
  5cf7d1:	setne  al
  5cf7d4:	test   al,al
  5cf7d6:	je     0x5cf827
  5cf7d8:	mov    ebx,0x0
  5cf7dd:	call   0xd28628
  5cf7e2:	mov    esi,0x0
  5cf7e7:	mov    rdi,rax
  5cf7ea:	call   0xd28e44
  5cf7ef:	mov    DWORD PTR [rip+0x1eb1fcf],eax        # 0x24817c4
  5cf7f5:	lea    rdi,[rip+0x1eb1f2c]        # 0x2481728
  5cf7fc:	call   0x44b648
  5cf801:	jmp    0x5cf827
  5cf803:	mov    r12d,edx
  5cf806:	mov    r13,rax
  5cf809:	test   bl,bl
  5cf80b:	jne    0x5cf819
  5cf80d:	lea    rdi,[rip+0x1eb1f14]        # 0x2481728
  5cf814:	call   0x44b418
  5cf819:	mov    rax,r13
  5cf81c:	movsxd rdx,r12d
  5cf81f:	mov    rdi,rax
  5cf822:	call   0x44b828
  5cf827:	lea    rax,[rip+0x1eb1f02]        # 0x2481730
  5cf82e:	movzx  eax,BYTE PTR [rax]
  5cf831:	test   al,al
  5cf833:	jne    0x5cf899
  5cf835:	lea    rdi,[rip+0x1eb1ef4]        # 0x2481730
  5cf83c:	call   0x44b2f8
  5cf841:	test   eax,eax
  5cf843:	setne  al
  5cf846:	test   al,al
  5cf848:	je     0x5cf899
  5cf84a:	mov    ebx,0x0
  5cf84f:	call   0xd28628
  5cf854:	mov    esi,0x1
  5cf859:	mov    rdi,rax
  5cf85c:	call   0xd28e44
  5cf861:	mov    DWORD PTR [rip+0x1eb1f61],eax        # 0x24817c8
  5cf867:	lea    rdi,[rip+0x1eb1ec2]        # 0x2481730
  5cf86e:	call   0x44b648
  5cf873:	jmp    0x5cf899
  5cf875:	mov    r12d,edx
  5cf878:	mov    r13,rax
  5cf87b:	test   bl,bl
  5cf87d:	jne    0x5cf88b
  5cf87f:	lea    rdi,[rip+0x1eb1eaa]        # 0x2481730
  5cf886:	call   0x44b418
  5cf88b:	mov    rax,r13
  5cf88e:	movsxd rdx,r12d
  5cf891:	mov    rdi,rax
  5cf894:	call   0x44b828
  5cf899:	lea    rax,[rip+0x1eb1e98]        # 0x2481738
  5cf8a0:	movzx  eax,BYTE PTR [rax]
  5cf8a3:	test   al,al
  5cf8a5:	jne    0x5cf90b
  5cf8a7:	lea    rdi,[rip+0x1eb1e8a]        # 0x2481738
  5cf8ae:	call   0x44b2f8
  5cf8b3:	test   eax,eax
  5cf8b5:	setne  al
  5cf8b8:	test   al,al
  5cf8ba:	je     0x5cf90b
  5cf8bc:	mov    ebx,0x0
  5cf8c1:	call   0xd28628
  5cf8c6:	mov    esi,0x2
  5cf8cb:	mov    rdi,rax
  5cf8ce:	call   0xd28e44
  5cf8d3:	mov    DWORD PTR [rip+0x1eb1ef3],eax        # 0x24817cc
  5cf8d9:	lea    rdi,[rip+0x1eb1e58]        # 0x2481738
  5cf8e0:	call   0x44b648
  5cf8e5:	jmp    0x5cf90b
  5cf8e7:	mov    r12d,edx
  5cf8ea:	mov    r13,rax
  5cf8ed:	test   bl,bl
  5cf8ef:	jne    0x5cf8fd
  5cf8f1:	lea    rdi,[rip+0x1eb1e40]        # 0x2481738
  5cf8f8:	call   0x44b418
  5cf8fd:	mov    rax,r13
  5cf900:	movsxd rdx,r12d
  5cf903:	mov    rdi,rax
  5cf906:	call   0x44b828
  5cf90b:	mov    eax,DWORD PTR [rip+0x1eb1eb3]        # 0x24817c4
  5cf911:	mov    DWORD PTR [rbp-0x24],eax
  5cf914:	cmp    QWORD PTR [rbp-0x40],0x0
  5cf919:	je     0x5cf9af
  5cf91f:	cmp    QWORD PTR [rbp-0x48],0x0
  5cf924:	je     0x5cf9af
  5cf92a:	mov    rax,QWORD PTR [rbp-0x40]
  5cf92e:	add    rax,0x1c0
  5cf934:	mov    esi,0x1cc
  5cf939:	mov    rdi,rax
  5cf93c:	call   0x4d483a
  5cf941:	add    DWORD PTR [rbp-0x24],eax
  5cf944:	mov    rax,QWORD PTR [rbp-0x40]
  5cf948:	add    rax,0x1c0
  5cf94e:	mov    esi,0x1ca
  5cf953:	mov    rdi,rax
  5cf956:	call   0x4d483a
  5cf95b:	mov    ebx,eax
  5cf95d:	mov    rax,QWORD PTR [rbp-0x48]
  5cf961:	add    rax,0x1c0
  5cf967:	mov    esi,0x1cb
  5cf96c:	mov    rdi,rax
  5cf96f:	call   0x4d483a
  5cf974:	mov    edx,ebx
  5cf976:	sub    edx,eax
  5cf978:	mov    eax,edx
  5cf97a:	add    DWORD PTR [rbp-0x24],eax
  5cf97d:	mov    eax,DWORD PTR [rip+0x1eb1e45]        # 0x24817c8
  5cf983:	cmp    DWORD PTR [rbp-0x24],eax
  5cf986:	jle    0x5cf98d
  5cf988:	mov    eax,DWORD PTR [rbp-0x24]
  5cf98b:	jmp    0x5cf993
  5cf98d:	mov    eax,DWORD PTR [rip+0x1eb1e35]        # 0x24817c8
  5cf993:	mov    DWORD PTR [rbp-0x24],eax
  5cf996:	mov    eax,DWORD PTR [rip+0x1eb1e30]        # 0x24817cc
  5cf99c:	cmp    DWORD PTR [rbp-0x24],eax
  5cf99f:	jge    0x5cf9a6
  5cf9a1:	mov    eax,DWORD PTR [rbp-0x24]
  5cf9a4:	jmp    0x5cf9ac
  5cf9a6:	mov    eax,DWORD PTR [rip+0x1eb1e20]        # 0x24817cc
  5cf9ac:	mov    DWORD PTR [rbp-0x24],eax
  5cf9af:	mov    eax,DWORD PTR [rbp-0x24]
  5cf9b2:	add    rsp,0x38
  5cf9b6:	pop    rbx
  5cf9b7:	pop    r12
  5cf9b9:	pop    r13
  5cf9bb:	leave
  5cf9bc:	ret
  5cf9bd:	nop


# ARCHIVE ENTRY: evidence/function-5cf9be.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000005cf9be <.data+0x1cf9be>:
  5cf9be:	push   rbp
  5cf9bf:	mov    rbp,rsp
  5cf9c2:	push   r13
  5cf9c4:	push   r12
  5cf9c6:	push   rbx
  5cf9c7:	sub    rsp,0x38
  5cf9cb:	mov    QWORD PTR [rbp-0x38],rdi
  5cf9cf:	mov    QWORD PTR [rbp-0x40],rsi
  5cf9d3:	mov    QWORD PTR [rbp-0x48],rdx
  5cf9d7:	lea    rax,[rip+0x1eb1d62]        # 0x2481740
  5cf9de:	movzx  eax,BYTE PTR [rax]
  5cf9e1:	test   al,al
  5cf9e3:	jne    0x5cfa49
  5cf9e5:	lea    rdi,[rip+0x1eb1d54]        # 0x2481740
  5cf9ec:	call   0x44b2f8
  5cf9f1:	test   eax,eax
  5cf9f3:	setne  al
  5cf9f6:	test   al,al
  5cf9f8:	je     0x5cfa49
  5cf9fa:	mov    ebx,0x0
  5cf9ff:	call   0xd28628
  5cfa04:	mov    esi,0x3
  5cfa09:	mov    rdi,rax
  5cfa0c:	call   0xd28e44
  5cfa11:	mov    DWORD PTR [rip+0x1eb1da1],eax        # 0x24817b8
  5cfa17:	lea    rdi,[rip+0x1eb1d22]        # 0x2481740
  5cfa1e:	call   0x44b648
  5cfa23:	jmp    0x5cfa49
  5cfa25:	mov    r12d,edx
  5cfa28:	mov    r13,rax
  5cfa2b:	test   bl,bl
  5cfa2d:	jne    0x5cfa3b
  5cfa2f:	lea    rdi,[rip+0x1eb1d0a]        # 0x2481740
  5cfa36:	call   0x44b418
  5cfa3b:	mov    rax,r13
  5cfa3e:	movsxd rdx,r12d
  5cfa41:	mov    rdi,rax
  5cfa44:	call   0x44b828
  5cfa49:	lea    rax,[rip+0x1eb1cf8]        # 0x2481748
  5cfa50:	movzx  eax,BYTE PTR [rax]
  5cfa53:	test   al,al
  5cfa55:	jne    0x5cfabb
  5cfa57:	lea    rdi,[rip+0x1eb1cea]        # 0x2481748
  5cfa5e:	call   0x44b2f8
  5cfa63:	test   eax,eax
  5cfa65:	setne  al
  5cfa68:	test   al,al
  5cfa6a:	je     0x5cfabb
  5cfa6c:	mov    ebx,0x0
  5cfa71:	call   0xd28628
  5cfa76:	mov    esi,0x4
  5cfa7b:	mov    rdi,rax
  5cfa7e:	call   0xd28e44
  5cfa83:	mov    DWORD PTR [rip+0x1eb1d33],eax        # 0x24817bc
  5cfa89:	lea    rdi,[rip+0x1eb1cb8]        # 0x2481748
  5cfa90:	call   0x44b648
  5cfa95:	jmp    0x5cfabb
  5cfa97:	mov    r12d,edx
  5cfa9a:	mov    r13,rax
  5cfa9d:	test   bl,bl
  5cfa9f:	jne    0x5cfaad
  5cfaa1:	lea    rdi,[rip+0x1eb1ca0]        # 0x2481748
  5cfaa8:	call   0x44b418
  5cfaad:	mov    rax,r13
  5cfab0:	movsxd rdx,r12d
  5cfab3:	mov    rdi,rax
  5cfab6:	call   0x44b828
  5cfabb:	lea    rax,[rip+0x1eb1c8e]        # 0x2481750
  5cfac2:	movzx  eax,BYTE PTR [rax]
  5cfac5:	test   al,al
  5cfac7:	jne    0x5cfb2d
  5cfac9:	lea    rdi,[rip+0x1eb1c80]        # 0x2481750
  5cfad0:	call   0x44b2f8
  5cfad5:	test   eax,eax
  5cfad7:	setne  al
  5cfada:	test   al,al
  5cfadc:	je     0x5cfb2d
  5cfade:	mov    ebx,0x0
  5cfae3:	call   0xd28628
  5cfae8:	mov    esi,0x5
  5cfaed:	mov    rdi,rax
  5cfaf0:	call   0xd28e44
  5cfaf5:	mov    DWORD PTR [rip+0x1eb1cc5],eax        # 0x24817c0
  5cfafb:	lea    rdi,[rip+0x1eb1c4e]        # 0x2481750
  5cfb02:	call   0x44b648
  5cfb07:	jmp    0x5cfb2d
  5cfb09:	mov    r12d,edx
  5cfb0c:	mov    r13,rax
  5cfb0f:	test   bl,bl
  5cfb11:	jne    0x5cfb1f
  5cfb13:	lea    rdi,[rip+0x1eb1c36]        # 0x2481750
  5cfb1a:	call   0x44b418
  5cfb1f:	mov    rax,r13
  5cfb22:	movsxd rdx,r12d
  5cfb25:	mov    rdi,rax
  5cfb28:	call   0x44b828
  5cfb2d:	mov    eax,DWORD PTR [rip+0x1eb1c85]        # 0x24817b8
  5cfb33:	mov    DWORD PTR [rbp-0x24],eax
  5cfb36:	cmp    QWORD PTR [rbp-0x40],0x0
  5cfb3b:	je     0x5cfbd1
  5cfb41:	cmp    QWORD PTR [rbp-0x48],0x0
  5cfb46:	je     0x5cfbd1
  5cfb4c:	mov    rax,QWORD PTR [rbp-0x40]
  5cfb50:	add    rax,0x1c0
  5cfb56:	mov    esi,0x1cf
  5cfb5b:	mov    rdi,rax
  5cfb5e:	call   0x4d483a
  5cfb63:	add    DWORD PTR [rbp-0x24],eax
  5cfb66:	mov    rax,QWORD PTR [rbp-0x40]
  5cfb6a:	add    rax,0x1c0
  5cfb70:	mov    esi,0x1cd
  5cfb75:	mov    rdi,rax
  5cfb78:	call   0x4d483a
  5cfb7d:	mov    ebx,eax
  5cfb7f:	mov    rax,QWORD PTR [rbp-0x48]
  5cfb83:	add    rax,0x1c0
  5cfb89:	mov    esi,0x1ce
  5cfb8e:	mov    rdi,rax
  5cfb91:	call   0x4d483a
  5cfb96:	mov    edx,ebx
  5cfb98:	sub    edx,eax
  5cfb9a:	mov    eax,edx
  5cfb9c:	add    DWORD PTR [rbp-0x24],eax
  5cfb9f:	mov    eax,DWORD PTR [rip+0x1eb1c17]        # 0x24817bc
  5cfba5:	cmp    DWORD PTR [rbp-0x24],eax
  5cfba8:	jle    0x5cfbaf
  5cfbaa:	mov    eax,DWORD PTR [rbp-0x24]
  5cfbad:	jmp    0x5cfbb5
  5cfbaf:	mov    eax,DWORD PTR [rip+0x1eb1c07]        # 0x24817bc
  5cfbb5:	mov    DWORD PTR [rbp-0x24],eax
  5cfbb8:	mov    eax,DWORD PTR [rip+0x1eb1c02]        # 0x24817c0
  5cfbbe:	cmp    DWORD PTR [rbp-0x24],eax
  5cfbc1:	jge    0x5cfbc8
  5cfbc3:	mov    eax,DWORD PTR [rbp-0x24]
  5cfbc6:	jmp    0x5cfbce
  5cfbc8:	mov    eax,DWORD PTR [rip+0x1eb1bf2]        # 0x24817c0
  5cfbce:	mov    DWORD PTR [rbp-0x24],eax
  5cfbd1:	mov    eax,DWORD PTR [rbp-0x24]
  5cfbd4:	add    rsp,0x38
  5cfbd8:	pop    rbx
  5cfbd9:	pop    r12
  5cfbdb:	pop    r13
  5cfbdd:	leave
  5cfbde:	ret
  5cfbdf:	nop


# ARCHIVE ENTRY: evidence/function-5cfbe0.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000005cfbe0 <.data+0x1cfbe0>:
  5cfbe0:	push   rbp
  5cfbe1:	mov    rbp,rsp
  5cfbe4:	sub    rsp,0x30
  5cfbe8:	mov    QWORD PTR [rbp-0x18],rdi
  5cfbec:	mov    QWORD PTR [rbp-0x20],rsi
  5cfbf0:	mov    QWORD PTR [rbp-0x28],rdx
  5cfbf4:	mov    DWORD PTR [rbp-0x4],0x32
  5cfbfb:	cmp    QWORD PTR [rbp-0x20],0x0
  5cfc00:	je     0x5cfc6f
  5cfc02:	cmp    QWORD PTR [rbp-0x28],0x0
  5cfc07:	je     0x5cfc6f
  5cfc09:	mov    rax,QWORD PTR [rbp-0x20]
  5cfc0d:	mov    rdi,rax
  5cfc10:	call   0x4b9eee
  5cfc15:	test   eax,eax
  5cfc17:	je     0x5cfc30
  5cfc19:	mov    rax,QWORD PTR [rbp-0x28]
  5cfc1d:	mov    rdi,rax
  5cfc20:	call   0x4b9eee
  5cfc25:	test   eax,eax
  5cfc27:	je     0x5cfc30
  5cfc29:	mov    eax,0x1
  5cfc2e:	jmp    0x5cfc35
  5cfc30:	mov    eax,0x0
  5cfc35:	test   al,al
  5cfc37:	je     0x5cfc55
  5cfc39:	mov    rdx,QWORD PTR [rbp-0x28]
  5cfc3d:	mov    rcx,QWORD PTR [rbp-0x20]
  5cfc41:	mov    rax,QWORD PTR [rbp-0x18]
  5cfc45:	mov    rsi,rcx
  5cfc48:	mov    rdi,rax
  5cfc4b:	call   0x5cfd98
  5cfc50:	mov    DWORD PTR [rbp-0x4],eax
  5cfc53:	jmp    0x5cfc6f
  5cfc55:	mov    rdx,QWORD PTR [rbp-0x28]
  5cfc59:	mov    rcx,QWORD PTR [rbp-0x20]
  5cfc5d:	mov    rax,QWORD PTR [rbp-0x18]
  5cfc61:	mov    rsi,rcx
  5cfc64:	mov    rdi,rax
  5cfc67:	call   0x5d00dc
  5cfc6c:	mov    DWORD PTR [rbp-0x4],eax
  5cfc6f:	mov    eax,DWORD PTR [rbp-0x4]
  5cfc72:	leave
  5cfc73:	ret


# ARCHIVE ENTRY: evidence/function-5cfc74.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000005cfc74 <.data+0x1cfc74>:
  5cfc74:	push   rbp
  5cfc75:	mov    rbp,rsp
  5cfc78:	sub    rsp,0x30
  5cfc7c:	mov    QWORD PTR [rbp-0x18],rdi
  5cfc80:	mov    QWORD PTR [rbp-0x20],rsi
  5cfc84:	mov    QWORD PTR [rbp-0x28],rdx
  5cfc88:	mov    DWORD PTR [rbp-0xc],0x0
  5cfc8f:	mov    DWORD PTR [rbp-0x8],0x0
  5cfc96:	mov    DWORD PTR [rbp-0x4],0x3e8
  5cfc9d:	cmp    QWORD PTR [rbp-0x20],0x0
  5cfca2:	je     0x5cfd93
  5cfca8:	cmp    QWORD PTR [rbp-0x28],0x0
  5cfcad:	je     0x5cfd93
  5cfcb3:	mov    rax,QWORD PTR [rbp-0x20]
  5cfcb7:	mov    rdi,rax
  5cfcba:	call   0x4b9eee
  5cfcbf:	test   eax,eax
  5cfcc1:	je     0x5cfcda
  5cfcc3:	mov    rax,QWORD PTR [rbp-0x28]
  5cfcc7:	mov    rdi,rax
  5cfcca:	call   0x4b9eee
  5cfccf:	test   eax,eax
  5cfcd1:	je     0x5cfcda
  5cfcd3:	mov    eax,0x1
  5cfcd8:	jmp    0x5cfcdf
  5cfcda:	mov    eax,0x0
  5cfcdf:	test   al,al
  5cfce1:	je     0x5cfd0f
  5cfce3:	call   0xd28628
  5cfce8:	mov    esi,0x1e
  5cfced:	mov    rdi,rax
  5cfcf0:	call   0xd28e44
  5cfcf5:	mov    DWORD PTR [rbp-0xc],eax
  5cfcf8:	call   0xd28628
  5cfcfd:	mov    esi,0x1f
  5cfd02:	mov    rdi,rax
  5cfd05:	call   0xd28e44
  5cfd0a:	mov    DWORD PTR [rbp-0x8],eax
  5cfd0d:	jmp    0x5cfd39
  5cfd0f:	call   0xd28628
  5cfd14:	mov    esi,0x1c
  5cfd19:	mov    rdi,rax
  5cfd1c:	call   0xd28e44
  5cfd21:	mov    DWORD PTR [rbp-0xc],eax
  5cfd24:	call   0xd28628
  5cfd29:	mov    esi,0x1d
  5cfd2e:	mov    rdi,rax
  5cfd31:	call   0xd28e44
  5cfd36:	mov    DWORD PTR [rbp-0x8],eax
  5cfd39:	mov    rax,QWORD PTR [rbp-0x20]
  5cfd3d:	add    rax,0x1c0
  5cfd43:	mov    esi,0x1db
  5cfd48:	mov    rdi,rax
  5cfd4b:	call   0x4d483a
  5cfd50:	add    DWORD PTR [rbp-0x4],eax
  5cfd53:	mov    rax,QWORD PTR [rbp-0x28]
  5cfd57:	add    rax,0x1c0
  5cfd5d:	mov    esi,0x1dc
  5cfd62:	mov    rdi,rax
  5cfd65:	call   0x4d483a
  5cfd6a:	sub    DWORD PTR [rbp-0x4],eax
  5cfd6d:	mov    eax,DWORD PTR [rbp-0x4]
  5cfd70:	cmp    eax,DWORD PTR [rbp-0xc]
  5cfd73:	jle    0x5cfd7a
  5cfd75:	mov    eax,DWORD PTR [rbp-0x4]
  5cfd78:	jmp    0x5cfd7d
  5cfd7a:	mov    eax,DWORD PTR [rbp-0xc]
  5cfd7d:	mov    DWORD PTR [rbp-0x4],eax
  5cfd80:	mov    eax,DWORD PTR [rbp-0x4]
  5cfd83:	cmp    eax,DWORD PTR [rbp-0x8]
  5cfd86:	jge    0x5cfd8d
  5cfd88:	mov    eax,DWORD PTR [rbp-0x4]
  5cfd8b:	jmp    0x5cfd90
  5cfd8d:	mov    eax,DWORD PTR [rbp-0x8]
  5cfd90:	mov    DWORD PTR [rbp-0x4],eax
  5cfd93:	mov    eax,DWORD PTR [rbp-0x4]
  5cfd96:	leave
  5cfd97:	ret


# ARCHIVE ENTRY: evidence/function-5cfd98.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000005cfd98 <.data+0x1cfd98>:
  5cfd98:	push   rbp
  5cfd99:	mov    rbp,rsp
  5cfd9c:	push   r13
  5cfd9e:	push   r12
  5cfda0:	push   rbx
  5cfda1:	sub    rsp,0x38
  5cfda5:	mov    QWORD PTR [rbp-0x38],rdi
  5cfda9:	mov    QWORD PTR [rbp-0x40],rsi
  5cfdad:	mov    QWORD PTR [rbp-0x48],rdx
  5cfdb1:	lea    rax,[rip+0x1eb19a0]        # 0x2481758
  5cfdb8:	movzx  eax,BYTE PTR [rax]
  5cfdbb:	test   al,al
  5cfdbd:	jne    0x5cfe23
  5cfdbf:	lea    rdi,[rip+0x1eb1992]        # 0x2481758
  5cfdc6:	call   0x44b2f8
  5cfdcb:	test   eax,eax
  5cfdcd:	setne  al
  5cfdd0:	test   al,al
  5cfdd2:	je     0x5cfe23
  5cfdd4:	mov    ebx,0x0
  5cfdd9:	call   0xd28628
  5cfdde:	mov    esi,0x6
  5cfde3:	mov    rdi,rax
  5cfde6:	call   0xd28e44
  5cfdeb:	mov    DWORD PTR [rip+0x1eb19b7],eax        # 0x24817a8
  5cfdf1:	lea    rdi,[rip+0x1eb1960]        # 0x2481758
  5cfdf8:	call   0x44b648
  5cfdfd:	jmp    0x5cfe23
  5cfdff:	mov    r12d,edx
  5cfe02:	mov    r13,rax
  5cfe05:	test   bl,bl
  5cfe07:	jne    0x5cfe15
  5cfe09:	lea    rdi,[rip+0x1eb1948]        # 0x2481758
  5cfe10:	call   0x44b418
  5cfe15:	mov    rax,r13
  5cfe18:	movsxd rdx,r12d
  5cfe1b:	mov    rdi,rax
  5cfe1e:	call   0x44b828
  5cfe23:	lea    rax,[rip+0x1eb1936]        # 0x2481760
  5cfe2a:	movzx  eax,BYTE PTR [rax]
  5cfe2d:	test   al,al
  5cfe2f:	jne    0x5cfe95
  5cfe31:	lea    rdi,[rip+0x1eb1928]        # 0x2481760
  5cfe38:	call   0x44b2f8
  5cfe3d:	test   eax,eax
  5cfe3f:	setne  al
  5cfe42:	test   al,al
  5cfe44:	je     0x5cfe95
  5cfe46:	mov    ebx,0x0
  5cfe4b:	call   0xd28628
  5cfe50:	mov    esi,0x7
  5cfe55:	mov    rdi,rax
  5cfe58:	call   0xd28e44
  5cfe5d:	mov    DWORD PTR [rip+0x1eb1949],eax        # 0x24817ac
  5cfe63:	lea    rdi,[rip+0x1eb18f6]        # 0x2481760
  5cfe6a:	call   0x44b648
  5cfe6f:	jmp    0x5cfe95
  5cfe71:	mov    r12d,edx
  5cfe74:	mov    r13,rax
  5cfe77:	test   bl,bl
  5cfe79:	jne    0x5cfe87
  5cfe7b:	lea    rdi,[rip+0x1eb18de]        # 0x2481760
  5cfe82:	call   0x44b418
  5cfe87:	mov    rax,r13
  5cfe8a:	movsxd rdx,r12d
  5cfe8d:	mov    rdi,rax
  5cfe90:	call   0x44b828
  5cfe95:	lea    rax,[rip+0x1eb18cc]        # 0x2481768
  5cfe9c:	movzx  eax,BYTE PTR [rax]
  5cfe9f:	test   al,al
  5cfea1:	jne    0x5cff07
  5cfea3:	lea    rdi,[rip+0x1eb18be]        # 0x2481768
  5cfeaa:	call   0x44b2f8
  5cfeaf:	test   eax,eax
  5cfeb1:	setne  al
  5cfeb4:	test   al,al
  5cfeb6:	je     0x5cff07
  5cfeb8:	mov    ebx,0x0
  5cfebd:	call   0xd28628
  5cfec2:	mov    esi,0x8
  5cfec7:	mov    rdi,rax
  5cfeca:	call   0xd28e44
  5cfecf:	mov    DWORD PTR [rip+0x1eb18db],eax        # 0x24817b0
  5cfed5:	lea    rdi,[rip+0x1eb188c]        # 0x2481768
  5cfedc:	call   0x44b648
  5cfee1:	jmp    0x5cff07
  5cfee3:	mov    r12d,edx
  5cfee6:	mov    r13,rax
  5cfee9:	test   bl,bl
  5cfeeb:	jne    0x5cfef9
  5cfeed:	lea    rdi,[rip+0x1eb1874]        # 0x2481768
  5cfef4:	call   0x44b418
  5cfef9:	mov    rax,r13
  5cfefc:	movsxd rdx,r12d
  5cfeff:	mov    rdi,rax
  5cff02:	call   0x44b828
  5cff07:	lea    rax,[rip+0x1eb1862]        # 0x2481770
  5cff0e:	movzx  eax,BYTE PTR [rax]
  5cff11:	test   al,al
  5cff13:	jne    0x5cff79
  5cff15:	lea    rdi,[rip+0x1eb1854]        # 0x2481770
  5cff1c:	call   0x44b2f8
  5cff21:	test   eax,eax
  5cff23:	setne  al
  5cff26:	test   al,al
  5cff28:	je     0x5cff79
  5cff2a:	mov    ebx,0x0
  5cff2f:	call   0xd28628
  5cff34:	mov    esi,0x9
  5cff39:	mov    rdi,rax
  5cff3c:	call   0xd28e44
  5cff41:	mov    DWORD PTR [rip+0x1eb186d],eax        # 0x24817b4
  5cff47:	lea    rdi,[rip+0x1eb1822]        # 0x2481770
  5cff4e:	call   0x44b648
  5cff53:	jmp    0x5cff79
  5cff55:	mov    r12d,edx
  5cff58:	mov    r13,rax
  5cff5b:	test   bl,bl
  5cff5d:	jne    0x5cff6b
  5cff5f:	lea    rdi,[rip+0x1eb180a]        # 0x2481770
  5cff66:	call   0x44b418
  5cff6b:	mov    rax,r13
  5cff6e:	movsxd rdx,r12d
  5cff71:	mov    rdi,rax
  5cff74:	call   0x44b828
  5cff79:	mov    DWORD PTR [rbp-0x30],0x0
  5cff80:	mov    DWORD PTR [rbp-0x2c],0x0
  5cff87:	mov    eax,0x0
  5cff8c:	mov    DWORD PTR [rbp-0x28],eax
  5cff8f:	mov    eax,0x0
  5cff94:	mov    DWORD PTR [rbp-0x24],eax
  5cff97:	cmp    QWORD PTR [rbp-0x40],0x0
  5cff9c:	je     0x5d00cd
  5cffa2:	cmp    QWORD PTR [rbp-0x48],0x0
  5cffa7:	je     0x5d00cd
  5cffad:	mov    rax,QWORD PTR [rbp-0x40]
  5cffb1:	add    rax,0x1c0
  5cffb7:	mov    esi,0x1d9
  5cffbc:	mov    rdi,rax
  5cffbf:	call   0x4d483a
  5cffc4:	cvtsi2ss xmm0,eax
  5cffc8:	movss  DWORD PTR [rbp-0x28],xmm0
  5cffcd:	mov    rax,QWORD PTR [rbp-0x48]
  5cffd1:	add    rax,0x1c0
  5cffd7:	mov    esi,0x1d8
  5cffdc:	mov    rdi,rax
  5cffdf:	call   0x4d483a
  5cffe4:	cvtsi2ss xmm0,eax
  5cffe8:	movss  DWORD PTR [rbp-0x24],xmm0
  5cffed:	movss  xmm1,DWORD PTR [rip+0xdc39eb]        # 0x13939e0
  5cfff5:	movss  xmm0,DWORD PTR [rbp-0x24]
  5cfffa:	ucomiss xmm0,xmm1
  5cfffd:	seta   al
  5d0000:	test   al,al
  5d0002:	je     0x5d0009
  5d0004:	mov    eax,DWORD PTR [rbp-0x24]
  5d0007:	jmp    0x5d000e
  5d0009:	mov    eax,0x3f800000
  5d000e:	mov    DWORD PTR [rbp-0x24],eax
  5d0011:	mov    eax,DWORD PTR [rip+0x1eb1791]        # 0x24817a8
  5d0017:	cvtsi2ss xmm0,eax
  5d001b:	mulss  xmm0,DWORD PTR [rbp-0x24]
  5d0020:	movss  xmm1,DWORD PTR [rbp-0x28]
  5d0025:	movaps xmm2,xmm1
  5d0028:	divss  xmm2,xmm0
  5d002c:	movaps xmm0,xmm2
  5d002f:	unpcklps xmm0,xmm0
  5d0032:	cvtps2pd xmm0,xmm0
  5d0035:	movsd  xmm1,QWORD PTR [rip+0xdc3983]        # 0x13939c0
  5d003d:	mulsd  xmm0,xmm1
  5d0041:	cvttsd2si edx,xmm0
  5d0045:	mov    eax,DWORD PTR [rip+0x1eb1761]        # 0x24817ac
  5d004b:	imul   eax,edx
  5d004e:	mov    edx,0x64
  5d0053:	mov    ecx,edx
  5d0055:	sub    ecx,eax
  5d0057:	mov    eax,ecx
  5d0059:	mov    DWORD PTR [rbp-0x2c],eax
  5d005c:	mov    rax,QWORD PTR [rbp-0x48]
  5d0060:	add    rax,0x1c0
  5d0066:	mov    esi,0x1d1
  5d006b:	mov    rdi,rax
  5d006e:	call   0x4d483a
  5d0073:	add    DWORD PTR [rbp-0x2c],eax
  5d0076:	mov    eax,0x64
  5d007b:	sub    eax,DWORD PTR [rbp-0x2c]
  5d007e:	mov    DWORD PTR [rbp-0x30],eax
  5d0081:	mov    rax,QWORD PTR [rbp-0x40]
  5d0085:	add    rax,0x1c0
  5d008b:	mov    esi,0x1d3
  5d0090:	mov    rdi,rax
  5d0093:	call   0x4d483a
  5d0098:	add    DWORD PTR [rbp-0x30],eax
  5d009b:	mov    eax,DWORD PTR [rip+0x1eb170f]        # 0x24817b0
  5d00a1:	cmp    DWORD PTR [rbp-0x30],eax
  5d00a4:	jle    0x5d00ab
  5d00a6:	mov    eax,DWORD PTR [rbp-0x30]
  5d00a9:	jmp    0x5d00b1
  5d00ab:	mov    eax,DWORD PTR [rip+0x1eb16ff]        # 0x24817b0
  5d00b1:	mov    DWORD PTR [rbp-0x30],eax
  5d00b4:	mov    eax,DWORD PTR [rip+0x1eb16fa]        # 0x24817b4
  5d00ba:	cmp    DWORD PTR [rbp-0x30],eax
  5d00bd:	jge    0x5d00c4
  5d00bf:	mov    eax,DWORD PTR [rbp-0x30]
  5d00c2:	jmp    0x5d00ca
  5d00c4:	mov    eax,DWORD PTR [rip+0x1eb16ea]        # 0x24817b4
  5d00ca:	mov    DWORD PTR [rbp-0x30],eax
  5d00cd:	mov    eax,DWORD PTR [rbp-0x30]
  5d00d0:	add    rsp,0x38
  5d00d4:	pop    rbx
  5d00d5:	pop    r12
  5d00d7:	pop    r13
  5d00d9:	leave
  5d00da:	ret
  5d00db:	nop


# ARCHIVE ENTRY: evidence/function-5d00dc.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000005d00dc <.data+0x1d00dc>:
  5d00dc:	push   rbp
  5d00dd:	mov    rbp,rsp
  5d00e0:	push   r13
  5d00e2:	push   r12
  5d00e4:	push   rbx
  5d00e5:	sub    rsp,0x38
  5d00e9:	mov    QWORD PTR [rbp-0x38],rdi
  5d00ed:	mov    QWORD PTR [rbp-0x40],rsi
  5d00f1:	mov    QWORD PTR [rbp-0x48],rdx
  5d00f5:	lea    rax,[rip+0x1eb167c]        # 0x2481778
  5d00fc:	movzx  eax,BYTE PTR [rax]
  5d00ff:	test   al,al
  5d0101:	jne    0x5d0167
  5d0103:	lea    rdi,[rip+0x1eb166e]        # 0x2481778
  5d010a:	call   0x44b2f8
  5d010f:	test   eax,eax
  5d0111:	setne  al
  5d0114:	test   al,al
  5d0116:	je     0x5d0167
  5d0118:	mov    ebx,0x0
  5d011d:	call   0xd28628
  5d0122:	mov    esi,0xa
  5d0127:	mov    rdi,rax
  5d012a:	call   0xd28e44
  5d012f:	mov    DWORD PTR [rip+0x1eb1663],eax        # 0x2481798
  5d0135:	lea    rdi,[rip+0x1eb163c]        # 0x2481778
  5d013c:	call   0x44b648
  5d0141:	jmp    0x5d0167
  5d0143:	mov    r12d,edx
  5d0146:	mov    r13,rax
  5d0149:	test   bl,bl
  5d014b:	jne    0x5d0159
  5d014d:	lea    rdi,[rip+0x1eb1624]        # 0x2481778
  5d0154:	call   0x44b418
  5d0159:	mov    rax,r13
  5d015c:	movsxd rdx,r12d
  5d015f:	mov    rdi,rax
  5d0162:	call   0x44b828
  5d0167:	lea    rax,[rip+0x1eb1612]        # 0x2481780
  5d016e:	movzx  eax,BYTE PTR [rax]
  5d0171:	test   al,al
  5d0173:	jne    0x5d01d9
  5d0175:	lea    rdi,[rip+0x1eb1604]        # 0x2481780
  5d017c:	call   0x44b2f8
  5d0181:	test   eax,eax
  5d0183:	setne  al
  5d0186:	test   al,al
  5d0188:	je     0x5d01d9
  5d018a:	mov    ebx,0x0
  5d018f:	call   0xd28628
  5d0194:	mov    esi,0xb
  5d0199:	mov    rdi,rax
  5d019c:	call   0xd28e44
  5d01a1:	mov    DWORD PTR [rip+0x1eb15f5],eax        # 0x248179c
  5d01a7:	lea    rdi,[rip+0x1eb15d2]        # 0x2481780
  5d01ae:	call   0x44b648
  5d01b3:	jmp    0x5d01d9
  5d01b5:	mov    r12d,edx
  5d01b8:	mov    r13,rax
  5d01bb:	test   bl,bl
  5d01bd:	jne    0x5d01cb
  5d01bf:	lea    rdi,[rip+0x1eb15ba]        # 0x2481780
  5d01c6:	call   0x44b418
  5d01cb:	mov    rax,r13
  5d01ce:	movsxd rdx,r12d
  5d01d1:	mov    rdi,rax
  5d01d4:	call   0x44b828
  5d01d9:	lea    rax,[rip+0x1eb15a8]        # 0x2481788
  5d01e0:	movzx  eax,BYTE PTR [rax]
  5d01e3:	test   al,al
  5d01e5:	jne    0x5d024b
  5d01e7:	lea    rdi,[rip+0x1eb159a]        # 0x2481788
  5d01ee:	call   0x44b2f8
  5d01f3:	test   eax,eax
  5d01f5:	setne  al
  5d01f8:	test   al,al
  5d01fa:	je     0x5d024b
  5d01fc:	mov    ebx,0x0
  5d0201:	call   0xd28628
  5d0206:	mov    esi,0xc
  5d020b:	mov    rdi,rax
  5d020e:	call   0xd28e44
  5d0213:	mov    DWORD PTR [rip+0x1eb1587],eax        # 0x24817a0
  5d0219:	lea    rdi,[rip+0x1eb1568]        # 0x2481788
  5d0220:	call   0x44b648
  5d0225:	jmp    0x5d024b
  5d0227:	mov    r12d,edx
  5d022a:	mov    r13,rax
  5d022d:	test   bl,bl
  5d022f:	jne    0x5d023d
  5d0231:	lea    rdi,[rip+0x1eb1550]        # 0x2481788
  5d0238:	call   0x44b418
  5d023d:	mov    rax,r13
  5d0240:	movsxd rdx,r12d
  5d0243:	mov    rdi,rax
  5d0246:	call   0x44b828
  5d024b:	lea    rax,[rip+0x1eb153e]        # 0x2481790
  5d0252:	movzx  eax,BYTE PTR [rax]
  5d0255:	test   al,al
  5d0257:	jne    0x5d02bd
  5d0259:	lea    rdi,[rip+0x1eb1530]        # 0x2481790
  5d0260:	call   0x44b2f8
  5d0265:	test   eax,eax
  5d0267:	setne  al
  5d026a:	test   al,al
  5d026c:	je     0x5d02bd
  5d026e:	mov    ebx,0x0
  5d0273:	call   0xd28628
  5d0278:	mov    esi,0xd
  5d027d:	mov    rdi,rax
  5d0280:	call   0xd28e44
  5d0285:	mov    DWORD PTR [rip+0x1eb1519],eax        # 0x24817a4
  5d028b:	lea    rdi,[rip+0x1eb14fe]        # 0x2481790
  5d0292:	call   0x44b648
  5d0297:	jmp    0x5d02bd
  5d0299:	mov    r12d,edx
  5d029c:	mov    r13,rax
  5d029f:	test   bl,bl
  5d02a1:	jne    0x5d02af
  5d02a3:	lea    rdi,[rip+0x1eb14e6]        # 0x2481790
  5d02aa:	call   0x44b418
  5d02af:	mov    rax,r13
  5d02b2:	movsxd rdx,r12d
  5d02b5:	mov    rdi,rax
  5d02b8:	call   0x44b828
  5d02bd:	mov    DWORD PTR [rbp-0x30],0x0
  5d02c4:	mov    DWORD PTR [rbp-0x2c],0x0
  5d02cb:	mov    eax,0x0
  5d02d0:	mov    DWORD PTR [rbp-0x28],eax
  5d02d3:	mov    eax,0x0
  5d02d8:	mov    DWORD PTR [rbp-0x24],eax
  5d02db:	cmp    QWORD PTR [rbp-0x40],0x0
  5d02e0:	je     0x5d040e
  5d02e6:	cmp    QWORD PTR [rbp-0x48],0x0
  5d02eb:	je     0x5d040e
  5d02f1:	mov    rax,QWORD PTR [rbp-0x40]
  5d02f5:	add    rax,0x1c0
  5d02fb:	mov    esi,0x1d9
  5d0300:	mov    rdi,rax
  5d0303:	call   0x4d483a
  5d0308:	cvtsi2ss xmm0,eax
  5d030c:	movss  DWORD PTR [rbp-0x28],xmm0
  5d0311:	mov    rax,QWORD PTR [rbp-0x48]
  5d0315:	add    rax,0x1c0
  5d031b:	mov    esi,0x1d8
  5d0320:	mov    rdi,rax
  5d0323:	call   0x4d483a
  5d0328:	cvtsi2ss xmm0,eax
  5d032c:	movss  DWORD PTR [rbp-0x24],xmm0
  5d0331:	movss  xmm1,DWORD PTR [rip+0xdc36a7]        # 0x13939e0
  5d0339:	movss  xmm0,DWORD PTR [rbp-0x24]
  5d033e:	ucomiss xmm0,xmm1
  5d0341:	seta   al
  5d0344:	test   al,al
  5d0346:	je     0x5d034d
  5d0348:	mov    eax,DWORD PTR [rbp-0x24]
  5d034b:	jmp    0x5d0352
  5d034d:	mov    eax,0x3f800000
  5d0352:	mov    DWORD PTR [rbp-0x24],eax
  5d0355:	movss  xmm0,DWORD PTR [rbp-0x28]
  5d035a:	cvtps2pd xmm0,xmm0
  5d035d:	movsd  xmm1,QWORD PTR [rip+0xdc365b]        # 0x13939c0
  5d0365:	mulsd  xmm0,xmm1
  5d0369:	mov    eax,DWORD PTR [rip+0x1eb1429]        # 0x2481798
  5d036f:	cvtsi2ss xmm1,eax
  5d0373:	mulss  xmm1,DWORD PTR [rbp-0x24]
  5d0378:	unpcklps xmm1,xmm1
  5d037b:	cvtps2pd xmm1,xmm1
  5d037e:	divsd  xmm0,xmm1
  5d0382:	cvttsd2si edx,xmm0
  5d0386:	mov    eax,DWORD PTR [rip+0x1eb1410]        # 0x248179c
  5d038c:	imul   eax,edx
  5d038f:	mov    edx,0x64
  5d0394:	mov    ecx,edx
  5d0396:	sub    ecx,eax
  5d0398:	mov    eax,ecx
  5d039a:	mov    DWORD PTR [rbp-0x2c],eax
  5d039d:	mov    rax,QWORD PTR [rbp-0x48]
  5d03a1:	add    rax,0x1c0
  5d03a7:	mov    esi,0x1d1
  5d03ac:	mov    rdi,rax
  5d03af:	call   0x4d483a
  5d03b4:	add    DWORD PTR [rbp-0x2c],eax
  5d03b7:	mov    eax,0x64
  5d03bc:	sub    eax,DWORD PTR [rbp-0x2c]
  5d03bf:	mov    DWORD PTR [rbp-0x30],eax
  5d03c2:	mov    rax,QWORD PTR [rbp-0x40]
  5d03c6:	add    rax,0x1c0
  5d03cc:	mov    esi,0x1d3
  5d03d1:	mov    rdi,rax
  5d03d4:	call   0x4d483a
  5d03d9:	add    DWORD PTR [rbp-0x30],eax
  5d03dc:	mov    eax,DWORD PTR [rip+0x1eb13be]        # 0x24817a0
  5d03e2:	cmp    DWORD PTR [rbp-0x30],eax
  5d03e5:	jle    0x5d03ec
  5d03e7:	mov    eax,DWORD PTR [rbp-0x30]
  5d03ea:	jmp    0x5d03f2
  5d03ec:	mov    eax,DWORD PTR [rip+0x1eb13ae]        # 0x24817a0
  5d03f2:	mov    DWORD PTR [rbp-0x30],eax
  5d03f5:	mov    eax,DWORD PTR [rip+0x1eb13a9]        # 0x24817a4
  5d03fb:	cmp    DWORD PTR [rbp-0x30],eax
  5d03fe:	jge    0x5d0405
  5d0400:	mov    eax,DWORD PTR [rbp-0x30]
  5d0403:	jmp    0x5d040b
  5d0405:	mov    eax,DWORD PTR [rip+0x1eb1399]        # 0x24817a4
  5d040b:	mov    DWORD PTR [rbp-0x30],eax
  5d040e:	mov    eax,DWORD PTR [rbp-0x30]
  5d0411:	add    rsp,0x38
  5d0415:	pop    rbx
  5d0416:	pop    r12
  5d0418:	pop    r13
  5d041a:	leave
  5d041b:	ret


# ARCHIVE ENTRY: evidence/function-5d816b.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000005d816b <.data+0x1d816b>:
  5d816b:	push   rbp
  5d816c:	mov    rbp,rsp
  5d816f:	mov    QWORD PTR [rbp-0x8],rdi
  5d8173:	mov    QWORD PTR [rbp-0x10],rsi
  5d8177:	mov    rax,QWORD PTR [rbp-0x10]
  5d817b:	mov    edx,DWORD PTR [rax]
  5d817d:	mov    rax,QWORD PTR [rbp-0x8]
  5d8181:	mov    eax,DWORD PTR [rax]
  5d8183:	cmp    edx,eax
  5d8185:	jge    0x5d818d
  5d8187:	mov    rax,QWORD PTR [rbp-0x10]
  5d818b:	jmp    0x5d8191
  5d818d:	mov    rax,QWORD PTR [rbp-0x8]
  5d8191:	leave
  5d8192:	ret
  5d8193:	nop


# ARCHIVE ENTRY: evidence/function-609580.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

0000000000609580 <.data+0x209580>:
  609580:	push   rbp
  609581:	mov    rbp,rsp
  609584:	push   rbx
  609585:	sub    rsp,0x68
  609589:	mov    QWORD PTR [rbp-0x68],rdi
  60958d:	mov    DWORD PTR [rbp-0x40],0x0
  609594:	mov    DWORD PTR [rbp-0x3c],0x0
  60959b:	mov    DWORD PTR [rbp-0x2c],0x78
  6095a2:	mov    rax,QWORD PTR [rbp-0x68]
  6095a6:	mov    rax,QWORD PTR [rax+0xa90]
  6095ad:	mov    eax,DWORD PTR [rax+0x15c]
  6095b3:	cmp    eax,0x7
  6095b6:	jne    0x6096bf
  6095bc:	mov    rax,QWORD PTR [rbp-0x68]
  6095c0:	mov    rax,QWORD PTR [rax+0xa90]
  6095c7:	mov    eax,DWORD PTR [rax+0xe8]
  6095cd:	test   eax,eax
  6095cf:	jle    0x6096bf
  6095d5:	mov    rax,QWORD PTR [rbp-0x68]
  6095d9:	mov    rax,QWORD PTR [rax+0xa90]
  6095e0:	mov    eax,DWORD PTR [rax+0x1348]
  6095e6:	test   eax,eax
  6095e8:	jle    0x6096bf
  6095ee:	mov    rax,QWORD PTR [rbp-0x68]
  6095f2:	mov    rax,QWORD PTR [rax+0xa90]
  6095f9:	mov    edx,DWORD PTR [rax+0xe8]
  6095ff:	mov    rax,QWORD PTR [rip+0x1884ec2]        # 0x1e8e4c8
  609606:	mov    rax,QWORD PTR [rax+0x12a9e8]
  60960d:	mov    esi,edx
  60960f:	mov    rdi,rax
  609612:	call   0x4bb42e
  609617:	mov    QWORD PTR [rbp-0x28],rax
  60961b:	cmp    QWORD PTR [rbp-0x28],0x0
  609620:	je     0x60964a
  609622:	mov    rax,QWORD PTR [rbp-0x28]
  609626:	mov    rdi,rax
  609629:	call   0x4b9eca
  60962e:	mov    rdx,QWORD PTR [rbp-0x68]
  609632:	mov    rdx,QWORD PTR [rdx+0xa90]
  609639:	mov    edx,DWORD PTR [rdx+0xec]
  60963f:	cmp    eax,edx
  609641:	jne    0x60964a
  609643:	mov    eax,0x1
  609648:	jmp    0x60964f
  60964a:	mov    eax,0x0
  60964f:	test   al,al
  609651:	je     0x609aeb
  609657:	mov    rax,QWORD PTR [rbp-0x28]
  60965b:	add    rax,0x1c0
  609661:	mov    esi,0x2a
  609666:	mov    rdi,rax
  609669:	call   0x4d483a
  60966e:	mov    rdx,QWORD PTR [rbp-0x68]
  609672:	mov    DWORD PTR [rdx+0xa8],eax
  609678:	mov    rax,QWORD PTR [rbp-0x28]
  60967c:	add    rax,0x1c0
  609682:	mov    esi,0x2d
  609687:	mov    rdi,rax
  60968a:	call   0x4d483a
  60968f:	mov    rdx,QWORD PTR [rbp-0x68]
  609693:	mov    DWORD PTR [rdx+0xb4],eax
  609699:	mov    rax,QWORD PTR [rbp-0x28]
  60969d:	add    rax,0x1c0
  6096a3:	mov    esi,0x9f
  6096a8:	mov    rdi,rax
  6096ab:	call   0x4d483a
  6096b0:	mov    rdx,QWORD PTR [rbp-0x68]
  6096b4:	mov    DWORD PTR [rdx+0x27c],eax
  6096ba:	jmp    0x609af2
  6096bf:	mov    rax,QWORD PTR [rbp-0x68]
  6096c3:	mov    rax,QWORD PTR [rax+0xa90]
  6096ca:	mov    eax,DWORD PTR [rax+0x15c]
  6096d0:	cmp    eax,0x5
  6096d3:	je     0x60970a
  6096d5:	mov    rax,QWORD PTR [rbp-0x68]
  6096d9:	mov    eax,DWORD PTR [rax+0xb8]
  6096df:	imul   eax,eax,0x64
  6096e2:	lea    ecx,[rax+0x2710]
  6096e8:	mov    edx,0x51eb851f
  6096ed:	mov    eax,ecx
  6096ef:	imul   edx
  6096f1:	sar    edx,0x5
  6096f4:	mov    eax,ecx
  6096f6:	sar    eax,0x1f
  6096f9:	sub    edx,eax
  6096fb:	mov    rax,QWORD PTR [rbp-0x68]
  6096ff:	mov    DWORD PTR [rax+0xb4],edx
  609705:	jmp    0x609af2
  60970a:	mov    rax,QWORD PTR [rbp-0x68]
  60970e:	mov    rax,QWORD PTR [rax+0xa90]
  609715:	mov    rdi,rax
  609718:	call   0x5ffb94
  60971d:	mov    QWORD PTR [rbp-0x38],rax
  609721:	cmp    QWORD PTR [rbp-0x38],0x0
  609726:	je     0x609aee
  60972c:	mov    rax,QWORD PTR [rbp-0x38]
  609730:	add    rax,0x3a8
  609736:	mov    esi,0x2
  60973b:	mov    rdi,rax
  60973e:	call   0x76997c
  609743:	mov    DWORD PTR [rbp-0x48],eax
  609746:	cmp    DWORD PTR [rbp-0x48],0x0
  60974a:	je     0x6097a0
  60974c:	mov    rax,QWORD PTR [rip+0x1884d75]        # 0x1e8e4c8
  609753:	mov    rax,QWORD PTR [rax+0x12a9f8]
  60975a:	mov    edx,DWORD PTR [rbp-0x48]
  60975d:	mov    esi,edx
  60975f:	mov    rdi,rax
  609762:	call   0x4f3e80
  609767:	mov    QWORD PTR [rbp-0x20],rax
  60976b:	cmp    QWORD PTR [rbp-0x20],0x0
  609770:	je     0x6097a0
  609772:	mov    rax,QWORD PTR [rbp-0x20]
  609776:	movzx  eax,WORD PTR [rax+0x96]
  60977d:	test   ax,ax
  609780:	je     0x6097a0
  609782:	mov    rax,QWORD PTR [rbp-0x20]
  609786:	movzx  eax,BYTE PTR [rax+0x581]
  60978d:	test   al,al
  60978f:	je     0x6097a0
  609791:	mov    rax,QWORD PTR [rbp-0x20]
  609795:	movzx  eax,WORD PTR [rax+0x84]
  60979c:	cwde
  60979d:	mov    DWORD PTR [rbp-0x2c],eax
  6097a0:	mov    rax,QWORD PTR [rbp-0x68]
  6097a4:	mov    edx,DWORD PTR [rax+0x48]
  6097a7:	mov    rax,QWORD PTR [rbp-0x68]
  6097ab:	mov    eax,DWORD PTR [rax+0x50]
  6097ae:	add    edx,eax
  6097b0:	mov    rax,QWORD PTR [rbp-0x68]
  6097b4:	mov    eax,DWORD PTR [rax+0x54]
  6097b7:	add    edx,eax
  6097b9:	mov    rax,QWORD PTR [rbp-0x68]
  6097bd:	mov    eax,DWORD PTR [rax+0x58]
  6097c0:	add    edx,eax
  6097c2:	mov    rax,QWORD PTR [rbp-0x68]
  6097c6:	mov    eax,DWORD PTR [rax+0x4c]
  6097c9:	lea    eax,[rdx+rax*1]
  6097cc:	mov    DWORD PTR [rbp-0x4c],eax
  6097cf:	mov    rax,QWORD PTR [rbp-0x68]
  6097d3:	mov    rax,QWORD PTR [rax+0xa90]
  6097da:	movzx  eax,BYTE PTR [rax+0xd4]
  6097e1:	test   al,al
  6097e3:	jne    0x6097e8
  6097e5:	sar    DWORD PTR [rbp-0x4c],1
  6097e8:	cvtsi2sd xmm0,DWORD PTR [rbp-0x4c]
  6097ed:	movsd  xmm1,QWORD PTR [rip+0xd94a4b]        # 0x139e240
  6097f5:	movapd xmm2,xmm0
  6097f9:	divsd  xmm2,xmm1
  6097fd:	movapd xmm1,xmm2
  609801:	mov    rax,QWORD PTR [rbp-0x68]
  609805:	mov    edx,DWORD PTR [rax+0x4c]
  609808:	mov    rax,QWORD PTR [rbp-0x68]
  60980c:	mov    eax,DWORD PTR [rax+0x168]
  609812:	add    eax,0x64
  609815:	mov    ecx,edx
  609817:	imul   ecx,eax
  60981a:	mov    edx,0x51eb851f
  60981f:	mov    eax,ecx
  609821:	imul   edx
  609823:	sar    edx,0x5
  609826:	mov    eax,ecx
  609828:	sar    eax,0x1f
  60982b:	mov    ecx,edx
  60982d:	sub    ecx,eax
  60982f:	mov    eax,ecx
  609831:	cvtsi2sd xmm0,eax
  609835:	movsd  xmm2,QWORD PTR [rip+0xd94a0b]        # 0x139e248
  60983d:	divsd  xmm0,xmm2
  609841:	addsd  xmm1,xmm0
  609845:	cvtsi2sd xmm0,DWORD PTR [rbp-0x40]
  60984a:	addsd  xmm0,xmm1
  60984e:	cvttsd2si eax,xmm0
  609852:	mov    DWORD PTR [rbp-0x54],eax
  609855:	mov    rax,QWORD PTR [rbp-0x68]
  609859:	mov    eax,DWORD PTR [rax+0xac]
  60985f:	add    eax,0x64
  609862:	mov    ecx,eax
  609864:	imul   ecx,DWORD PTR [rbp-0x54]
  609868:	mov    edx,0x51eb851f
  60986d:	mov    eax,ecx
  60986f:	imul   edx
  609871:	sar    edx,0x5
  609874:	mov    eax,ecx
  609876:	sar    eax,0x1f
  609879:	sub    edx,eax
  60987b:	mov    rax,QWORD PTR [rbp-0x68]
  60987f:	mov    eax,DWORD PTR [rax+0xb0]
  609885:	lea    eax,[rdx+rax*1]
  609888:	mov    DWORD PTR [rbp-0x54],eax
  60988b:	mov    rax,QWORD PTR [rbp-0x68]
  60988f:	mov    rax,QWORD PTR [rax+0xa90]
  609896:	mov    esi,0x2
  60989b:	mov    rdi,rax
  60989e:	call   0x4d48e2
  6098a3:	test   eax,eax
  6098a5:	setne  al
  6098a8:	test   al,al
  6098aa:	je     0x6098b9
  6098ac:	mov    rax,QWORD PTR [rbp-0x68]
  6098b0:	mov    eax,DWORD PTR [rax+0x608]
  6098b6:	add    DWORD PTR [rbp-0x54],eax
  6098b9:	mov    rax,QWORD PTR [rbp-0x38]
  6098bd:	add    rax,0x3a8
  6098c3:	mov    esi,0xa
  6098c8:	mov    rdi,rax
  6098cb:	call   0x76997c
  6098d0:	mov    DWORD PTR [rbp-0x44],eax
  6098d3:	cmp    DWORD PTR [rbp-0x44],0x0
  6098d7:	jle    0x609918
  6098d9:	mov    rax,QWORD PTR [rip+0x1884be8]        # 0x1e8e4c8
  6098e0:	mov    rax,QWORD PTR [rax+0x12a9f8]
  6098e7:	mov    edx,DWORD PTR [rbp-0x44]
  6098ea:	mov    esi,edx
  6098ec:	mov    rdi,rax
  6098ef:	call   0x4f3e80
  6098f4:	mov    QWORD PTR [rbp-0x18],rax
  6098f8:	cmp    QWORD PTR [rbp-0x18],0x0
  6098fd:	je     0x609918
  6098ff:	mov    rax,QWORD PTR [rbp-0x68]
  609903:	mov    edx,DWORD PTR [rax+0x60c]
  609909:	mov    rax,QWORD PTR [rbp-0x18]
  60990d:	movzx  eax,WORD PTR [rax+0x74]
  609911:	cwde
  609912:	imul   eax,edx
  609915:	add    DWORD PTR [rbp-0x54],eax
  609918:	mov    rax,QWORD PTR [rbp-0x68]
  60991c:	mov    edx,DWORD PTR [rax+0x4c]
  60991f:	mov    rax,QWORD PTR [rbp-0x68]
  609923:	mov    eax,DWORD PTR [rax+0x160]
  609929:	add    eax,0x64
  60992c:	mov    ecx,edx
  60992e:	imul   ecx,eax
  609931:	mov    edx,0x10624dd3
  609936:	mov    eax,ecx
  609938:	imul   edx
  60993a:	sar    edx,0x5
  60993d:	mov    eax,ecx
  60993f:	sar    eax,0x1f
  609942:	mov    ecx,edx
  609944:	sub    ecx,eax
  609946:	mov    eax,ecx
  609948:	mov    ebx,eax
  60994a:	add    ebx,DWORD PTR [rbp-0x2c]
  60994d:	mov    rax,QWORD PTR [rbp-0x68]
  609951:	mov    ecx,DWORD PTR [rax+0x58]
  609954:	mov    edx,0x92492493
  609959:	mov    eax,ecx
  60995b:	imul   edx
  60995d:	lea    eax,[rdx+rcx*1]
  609960:	mov    edx,eax
  609962:	sar    edx,0x2
  609965:	mov    eax,ecx
  609967:	sar    eax,0x1f
  60996a:	mov    ecx,edx
  60996c:	sub    ecx,eax
  60996e:	mov    eax,ecx
  609970:	lea    eax,[rbx+rax*1]
  609973:	imul   ecx,eax,0x64
  609976:	mov    edx,0x88888889
  60997b:	mov    eax,ecx
  60997d:	imul   edx
  60997f:	lea    eax,[rdx+rcx*1]
  609982:	mov    edx,eax
  609984:	sar    edx,0x6
  609987:	mov    eax,ecx
  609989:	sar    eax,0x1f
  60998c:	mov    ecx,edx
  60998e:	sub    ecx,eax
  609990:	mov    eax,ecx
  609992:	mov    DWORD PTR [rbp-0x58],eax
  609995:	mov    rax,QWORD PTR [rbp-0x68]
  609999:	mov    edx,DWORD PTR [rax+0xbc]
  60999f:	mov    rax,QWORD PTR [rbp-0x68]
  6099a3:	mov    eax,DWORD PTR [rax+0x220]
  6099a9:	cmp    edx,eax
  6099ab:	jle    0x6099ca
  6099ad:	mov    rax,QWORD PTR [rbp-0x68]
  6099b1:	mov    edx,DWORD PTR [rax+0xbc]
  6099b7:	mov    rax,QWORD PTR [rbp-0x68]
  6099bb:	mov    eax,DWORD PTR [rax+0x220]
  6099c1:	mov    ecx,edx
  6099c3:	sub    ecx,eax
  6099c5:	mov    eax,ecx
  6099c7:	mov    DWORD PTR [rbp-0x3c],eax
  6099ca:	mov    rax,QWORD PTR [rbp-0x68]
  6099ce:	mov    eax,DWORD PTR [rax+0xb8]
  6099d4:	add    eax,0x64
  6099d7:	sub    eax,DWORD PTR [rbp-0x3c]
  6099da:	mov    ecx,eax
  6099dc:	imul   ecx,DWORD PTR [rbp-0x58]
  6099e0:	mov    edx,0x51eb851f
  6099e5:	mov    eax,ecx
  6099e7:	imul   edx
  6099e9:	sar    edx,0x5
  6099ec:	mov    eax,ecx
  6099ee:	sar    eax,0x1f
  6099f1:	mov    ecx,edx
  6099f3:	sub    ecx,eax
  6099f5:	mov    eax,ecx
  6099f7:	mov    DWORD PTR [rbp-0x58],eax
  6099fa:	cmp    DWORD PTR [rbp-0x58],0xfa
  609a01:	jle    0x609a0a
  609a03:	mov    DWORD PTR [rbp-0x58],0xfa
  609a0a:	mov    rax,QWORD PTR [rbp-0x68]
  609a0e:	mov    ecx,DWORD PTR [rax+0x58]
  609a11:	mov    edx,0x66666667
  609a16:	mov    eax,ecx
  609a18:	imul   edx
  609a1a:	sar    edx,0x2
  609a1d:	mov    eax,ecx
  609a1f:	sar    eax,0x1f
  609a22:	sub    edx,eax
  609a24:	mov    rax,QWORD PTR [rbp-0x68]
  609a28:	mov    eax,DWORD PTR [rax+0x170]
  609a2e:	add    eax,0x64
  609a31:	mov    ecx,edx
  609a33:	imul   ecx,eax
  609a36:	mov    edx,0x51eb851f
  609a3b:	mov    eax,ecx
  609a3d:	imul   edx
  609a3f:	sar    edx,0x5
  609a42:	mov    eax,ecx
  609a44:	sar    eax,0x1f
  609a47:	mov    ecx,edx
  609a49:	sub    ecx,eax
  609a4b:	mov    eax,ecx
  609a4d:	lea    edx,[rax+0x1]
  609a50:	mov    rax,QWORD PTR [rbp-0x68]
  609a54:	mov    eax,DWORD PTR [rax+0x3a4]
  609a5a:	lea    eax,[rdx+rax*1]
  609a5d:	mov    DWORD PTR [rbp-0x50],eax
  609a60:	cmp    DWORD PTR [rbp-0x54],0x0
  609a64:	jg     0x609a6d
  609a66:	mov    DWORD PTR [rbp-0x54],0x1
  609a6d:	cmp    DWORD PTR [rbp-0x58],0x0
  609a71:	jg     0x609a7a
  609a73:	mov    DWORD PTR [rbp-0x58],0x1
  609a7a:	cmp    DWORD PTR [rbp-0x50],0x0
  609a7e:	jns    0x609a87
  609a80:	mov    DWORD PTR [rbp-0x50],0x0
  609a87:	cmp    DWORD PTR [rbp-0x50],0x64
  609a8b:	jle    0x609a94
  609a8d:	mov    DWORD PTR [rbp-0x50],0x64
  609a94:	mov    rax,QWORD PTR [rbp-0x68]
  609a98:	mov    edx,DWORD PTR [rbp-0x54]
  609a9b:	mov    DWORD PTR [rax+0xa8],edx
  609aa1:	mov    rax,QWORD PTR [rbp-0x68]
  609aa5:	mov    edx,DWORD PTR [rbp-0x58]
  609aa8:	mov    DWORD PTR [rax+0xb4],edx
  609aae:	mov    rax,QWORD PTR [rbp-0x68]
  609ab2:	mov    edx,DWORD PTR [rbp-0x50]
  609ab5:	mov    DWORD PTR [rax+0x27c],edx
  609abb:	cmp    QWORD PTR [rbp-0x38],0x0
  609ac0:	je     0x609af1
  609ac2:	mov    rax,QWORD PTR [rbp-0x38]
  609ac6:	mov    rdi,rax
  609ac9:	call   0x4b9edc
  609ace:	mov    ecx,0x0
  609ad3:	mov    edx,eax
  609ad5:	mov    esi,0x2
  609ada:	mov    rax,QWORD PTR [rip+0x1881767]        # 0x1e8b248
  609ae1:	mov    rdi,rax
  609ae4:	call   0xb101da
  609ae9:	jmp    0x609af2
  609aeb:	nop
  609aec:	jmp    0x609af2
  609aee:	nop
  609aef:	jmp    0x609af2
  609af1:	nop
  609af2:	add    rsp,0x68
  609af6:	pop    rbx
  609af7:	leave
  609af8:	ret


# ARCHIVE ENTRY: evidence/function-609b7e.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

0000000000609b7e <.data+0x209b7e>:
  609b7e:	push   rbp
  609b7f:	mov    rbp,rsp
  609b82:	push   rbx
  609b83:	sub    rsp,0x88
  609b8a:	mov    QWORD PTR [rbp-0x88],rdi
  609b91:	mov    rax,QWORD PTR [rbp-0x88]
  609b98:	mov    rax,QWORD PTR [rax+0xa90]
  609b9f:	mov    rdi,rax
  609ba2:	call   0x5ffb94
  609ba7:	mov    QWORD PTR [rbp-0x68],rax
  609bab:	mov    DWORD PTR [rbp-0x5c],0x0
  609bb2:	mov    DWORD PTR [rbp-0x58],0x0
  609bb9:	mov    DWORD PTR [rbp-0x54],0x0
  609bc0:	mov    DWORD PTR [rbp-0x50],0x0
  609bc7:	mov    DWORD PTR [rbp-0x4c],0x0
  609bce:	mov    rax,QWORD PTR [rbp-0x88]
  609bd5:	mov    rax,QWORD PTR [rax+0xa90]
  609bdc:	mov    eax,DWORD PTR [rax+0x15c]
  609be2:	cmp    eax,0x5
  609be5:	je     0x609e3e
  609beb:	mov    rax,QWORD PTR [rbp-0x88]
  609bf2:	mov    rax,QWORD PTR [rax+0xa90]
  609bf9:	movzx  eax,WORD PTR [rax+0x1820]
  609c00:	movsx  edx,ax
  609c03:	mov    rax,QWORD PTR [rbp-0x88]
  609c0a:	mov    eax,DWORD PTR [rax+0x74]
  609c0d:	add    edx,eax
  609c0f:	mov    rax,QWORD PTR [rbp-0x88]
  609c16:	mov    DWORD PTR [rax+0x6c],edx
  609c19:	mov    rax,QWORD PTR [rbp-0x88]
  609c20:	mov    edx,DWORD PTR [rax+0x6c]
  609c23:	mov    rax,QWORD PTR [rbp-0x88]
  609c2a:	mov    eax,DWORD PTR [rax+0x1ec]
  609c30:	add    eax,0x64
  609c33:	mov    ecx,edx
  609c35:	imul   ecx,eax
  609c38:	mov    edx,0x51eb851f
  609c3d:	mov    eax,ecx
  609c3f:	imul   edx
  609c41:	sar    edx,0x5
  609c44:	mov    eax,ecx
  609c46:	sar    eax,0x1f
  609c49:	sub    edx,eax
  609c4b:	mov    rax,QWORD PTR [rbp-0x88]
  609c52:	mov    DWORD PTR [rax+0x6c],edx
  609c55:	mov    rax,QWORD PTR [rbp-0x88]
  609c5c:	mov    eax,DWORD PTR [rax+0x6c]
  609c5f:	test   eax,eax
  609c61:	jns    0x609c71
  609c63:	mov    rax,QWORD PTR [rbp-0x88]
  609c6a:	mov    DWORD PTR [rax+0x6c],0x0
  609c71:	mov    rax,QWORD PTR [rbp-0x88]
  609c78:	mov    rax,QWORD PTR [rax+0xa90]
  609c7f:	mov    edx,DWORD PTR [rax+0x181c]
  609c85:	mov    rax,QWORD PTR [rbp-0x88]
  609c8c:	mov    eax,DWORD PTR [rax+0x70]
  609c8f:	add    edx,eax
  609c91:	mov    rax,QWORD PTR [rbp-0x88]
  609c98:	mov    DWORD PTR [rax+0x68],edx
  609c9b:	mov    rax,QWORD PTR [rbp-0x88]
  609ca2:	mov    edx,DWORD PTR [rax+0x68]
  609ca5:	mov    rax,QWORD PTR [rbp-0x88]
  609cac:	mov    eax,DWORD PTR [rax+0x1e8]
  609cb2:	add    eax,0x64
  609cb5:	mov    ecx,edx
  609cb7:	imul   ecx,eax
  609cba:	mov    edx,0x51eb851f
  609cbf:	mov    eax,ecx
  609cc1:	imul   edx
  609cc3:	sar    edx,0x5
  609cc6:	mov    eax,ecx
  609cc8:	sar    eax,0x1f
  609ccb:	sub    edx,eax
  609ccd:	mov    rax,QWORD PTR [rbp-0x88]
  609cd4:	mov    DWORD PTR [rax+0x68],edx
  609cd7:	mov    rax,QWORD PTR [rbp-0x88]
  609cde:	mov    eax,DWORD PTR [rax+0x68]
  609ce1:	test   eax,eax
  609ce3:	jns    0x609cf3
  609ce5:	mov    rax,QWORD PTR [rbp-0x88]
  609cec:	mov    DWORD PTR [rax+0x68],0x0
  609cf3:	mov    rax,QWORD PTR [rbp-0x88]
  609cfa:	mov    rax,QWORD PTR [rax+0xa90]
  609d01:	movzx  eax,WORD PTR [rax+0x1822]
  609d08:	cwde
  609d09:	mov    edx,eax
  609d0b:	sar    edx,0x8
  609d0e:	mov    rax,QWORD PTR [rbp-0x88]
  609d15:	mov    eax,DWORD PTR [rax+0x1dc]
  609d1b:	add    edx,eax
  609d1d:	mov    rax,QWORD PTR [rbp-0x88]
  609d24:	mov    eax,DWORD PTR [rax+0x2a0]
  609d2a:	sar    eax,0x6
  609d2d:	cmp    eax,0x3
  609d30:	jne    0x609d41
  609d32:	mov    rax,QWORD PTR [rbp-0x88]
  609d39:	mov    eax,DWORD PTR [rax+0x2c0]
  609d3f:	jmp    0x609d46
  609d41:	mov    eax,0x0
  609d46:	sub    edx,eax
  609d48:	mov    rax,QWORD PTR [rbp-0x88]
  609d4f:	mov    DWORD PTR [rax+0x278],edx
  609d55:	mov    rax,QWORD PTR [rbp-0x88]
  609d5c:	mov    edx,DWORD PTR [rax+0x278]
  609d62:	mov    rax,QWORD PTR [rbp-0x88]
  609d69:	mov    eax,DWORD PTR [rax+0x1e4]
  609d6f:	add    eax,0x64
  609d72:	mov    ecx,edx
  609d74:	imul   ecx,eax
  609d77:	mov    edx,0x51eb851f
  609d7c:	mov    eax,ecx
  609d7e:	imul   edx
  609d80:	sar    edx,0x5
  609d83:	mov    eax,ecx
  609d85:	sar    eax,0x1f
  609d88:	sub    edx,eax
  609d8a:	mov    rax,QWORD PTR [rbp-0x88]
  609d91:	mov    DWORD PTR [rax+0x278],edx
  609d97:	mov    rax,QWORD PTR [rbp-0x88]
  609d9e:	mov    rax,QWORD PTR [rax+0xa90]
  609da5:	movzx  eax,WORD PTR [rax+0x1822]
  609dac:	cwde
  609dad:	movzx  edx,al
  609db0:	mov    rax,QWORD PTR [rbp-0x88]
  609db7:	mov    eax,DWORD PTR [rax+0x1d8]
  609dbd:	add    edx,eax
  609dbf:	mov    rax,QWORD PTR [rbp-0x88]
  609dc6:	mov    eax,DWORD PTR [rax+0x2a0]
  609dcc:	sar    eax,0x6
  609dcf:	cmp    eax,0x3
  609dd2:	jne    0x609de3
  609dd4:	mov    rax,QWORD PTR [rbp-0x88]
  609ddb:	mov    eax,DWORD PTR [rax+0x2c0]
  609de1:	jmp    0x609de8
  609de3:	mov    eax,0x0
  609de8:	sub    edx,eax
  609dea:	mov    rax,QWORD PTR [rbp-0x88]
  609df1:	mov    DWORD PTR [rax+0x274],edx
  609df7:	mov    rax,QWORD PTR [rbp-0x88]
  609dfe:	mov    edx,DWORD PTR [rax+0x274]
  609e04:	mov    rax,QWORD PTR [rbp-0x88]
  609e0b:	mov    eax,DWORD PTR [rax+0x1e0]
  609e11:	add    eax,0x64
  609e14:	mov    ecx,edx
  609e16:	imul   ecx,eax
  609e19:	mov    edx,0x51eb851f
  609e1e:	mov    eax,ecx
  609e20:	imul   edx
  609e22:	sar    edx,0x5
  609e25:	mov    eax,ecx
  609e27:	sar    eax,0x1f
  609e2a:	sub    edx,eax
  609e2c:	mov    rax,QWORD PTR [rbp-0x88]
  609e33:	mov    DWORD PTR [rax+0x274],edx
  609e39:	jmp    0x60a6ce
  609e3e:	cmp    QWORD PTR [rbp-0x68],0x0
  609e43:	je     0x60a0a9
  609e49:	mov    DWORD PTR [rbp-0x48],0x0
  609e50:	mov    DWORD PTR [rbp-0x80],0x1
  609e57:	mov    DWORD PTR [rbp-0x7c],0x3
  609e5e:	mov    DWORD PTR [rbp-0x78],0x0
  609e65:	mov    DWORD PTR [rbp-0x44],0x0
  609e6c:	jmp    0x609efe
  609e71:	mov    eax,DWORD PTR [rbp-0x44]
  609e74:	cdqe
  609e76:	mov    eax,DWORD PTR [rbp+rax*4-0x80]
  609e7a:	mov    DWORD PTR [rbp-0x40],eax
  609e7d:	mov    rax,QWORD PTR [rbp-0x68]
  609e81:	lea    rdx,[rax+0x3a8]
  609e88:	mov    eax,DWORD PTR [rbp-0x40]
  609e8b:	mov    esi,eax
  609e8d:	mov    rdi,rdx
  609e90:	call   0x76997c
  609e95:	mov    DWORD PTR [rbp-0x3c],eax
  609e98:	cmp    DWORD PTR [rbp-0x3c],0x0
  609e9c:	jle    0x609efa
  609e9e:	mov    rax,QWORD PTR [rip+0x1884623]        # 0x1e8e4c8
  609ea5:	mov    rax,QWORD PTR [rax+0x12a9f8]
  609eac:	mov    edx,DWORD PTR [rbp-0x3c]
  609eaf:	mov    esi,edx
  609eb1:	mov    rdi,rax
  609eb4:	call   0x4f3e80
  609eb9:	mov    QWORD PTR [rbp-0x38],rax
  609ebd:	cmp    QWORD PTR [rbp-0x38],0x0
  609ec2:	je     0x609efa
  609ec4:	mov    rax,QWORD PTR [rbp-0x38]
  609ec8:	movzx  eax,WORD PTR [rax+0x96]
  609ecf:	test   ax,ax
  609ed2:	je     0x609efa
  609ed4:	mov    rax,QWORD PTR [rbp-0x38]
  609ed8:	movzx  eax,BYTE PTR [rax+0x581]
  609edf:	test   al,al
  609ee1:	je     0x609efa
  609ee3:	mov    rax,QWORD PTR [rbp-0x38]
  609ee7:	mov    eax,DWORD PTR [rax+0x7c]
  609eea:	add    DWORD PTR [rbp-0x58],eax
  609eed:	mov    rax,QWORD PTR [rbp-0x38]
  609ef1:	mov    eax,DWORD PTR [rax+0x80]
  609ef7:	add    DWORD PTR [rbp-0x50],eax
  609efa:	add    DWORD PTR [rbp-0x44],0x1
  609efe:	mov    eax,DWORD PTR [rbp-0x44]
  609f01:	cmp    eax,0x2
  609f04:	setbe  al
  609f07:	test   al,al
  609f09:	jne    0x609e71
  609f0f:	mov    DWORD PTR [rbp-0x2c],0x11
  609f16:	jmp    0x609f9c
  609f1b:	mov    rax,QWORD PTR [rbp-0x68]
  609f1f:	lea    rdx,[rax+0x3a8]
  609f26:	mov    eax,DWORD PTR [rbp-0x2c]
  609f29:	mov    esi,eax
  609f2b:	mov    rdi,rdx
  609f2e:	call   0x76997c
  609f33:	mov    DWORD PTR [rbp-0x48],eax
  609f36:	cmp    DWORD PTR [rbp-0x48],0x0
  609f3a:	jle    0x609f98
  609f3c:	mov    rax,QWORD PTR [rip+0x1884585]        # 0x1e8e4c8
  609f43:	mov    rax,QWORD PTR [rax+0x12a9f8]
  609f4a:	mov    edx,DWORD PTR [rbp-0x48]
  609f4d:	mov    esi,edx
  609f4f:	mov    rdi,rax
  609f52:	call   0x4f3e80
  609f57:	mov    QWORD PTR [rbp-0x28],rax
  609f5b:	cmp    QWORD PTR [rbp-0x28],0x0
  609f60:	je     0x609f98
  609f62:	mov    rax,QWORD PTR [rbp-0x28]
  609f66:	movzx  eax,WORD PTR [rax+0x96]
  609f6d:	test   ax,ax
  609f70:	je     0x609f98
  609f72:	mov    rax,QWORD PTR [rbp-0x28]
  609f76:	movzx  eax,BYTE PTR [rax+0x581]
  609f7d:	test   al,al
  609f7f:	je     0x609f98
  609f81:	mov    rax,QWORD PTR [rbp-0x28]
  609f85:	mov    eax,DWORD PTR [rax+0x7c]
  609f88:	add    DWORD PTR [rbp-0x58],eax
  609f8b:	mov    rax,QWORD PTR [rbp-0x28]
  609f8f:	mov    eax,DWORD PTR [rax+0x80]
  609f95:	add    DWORD PTR [rbp-0x50],eax
  609f98:	add    DWORD PTR [rbp-0x2c],0x1
  609f9c:	cmp    DWORD PTR [rbp-0x2c],0x13
  609fa0:	setle  al
  609fa3:	test   al,al
  609fa5:	jne    0x609f1b
  609fab:	mov    rax,QWORD PTR [rbp-0x68]
  609faf:	add    rax,0x3a8
  609fb5:	mov    esi,0xa
  609fba:	mov    rdi,rax
  609fbd:	call   0x76997c
  609fc2:	mov    DWORD PTR [rbp-0x48],eax
  609fc5:	cmp    DWORD PTR [rbp-0x48],0x0
  609fc9:	jle    0x60a0a9
  609fcf:	mov    rax,QWORD PTR [rip+0x18844f2]        # 0x1e8e4c8
  609fd6:	mov    rax,QWORD PTR [rax+0x12a9f8]
  609fdd:	mov    edx,DWORD PTR [rbp-0x48]
  609fe0:	mov    esi,edx
  609fe2:	mov    rdi,rax
  609fe5:	call   0x4f3e80
  609fea:	mov    QWORD PTR [rbp-0x20],rax
  609fee:	cmp    QWORD PTR [rbp-0x20],0x0
  609ff3:	je     0x60a0a9
  609ff9:	mov    rax,QWORD PTR [rbp-0x20]
  609ffd:	movzx  eax,WORD PTR [rax+0x96]
  60a004:	test   ax,ax
  60a007:	je     0x60a0a9
  60a00d:	mov    rax,QWORD PTR [rbp-0x20]
  60a011:	movzx  eax,BYTE PTR [rax+0x581]
  60a018:	test   al,al
  60a01a:	je     0x60a0a9
  60a020:	mov    rax,QWORD PTR [rbp-0x20]
  60a024:	mov    rdi,rax
  60a027:	call   0x4f261e
  60a02c:	mov    DWORD PTR [rbp-0x14],eax
  60a02f:	mov    rax,QWORD PTR [rbp-0x88]
  60a036:	mov    ebx,DWORD PTR [rax+0x4d8]
  60a03c:	mov    rax,QWORD PTR [rbp-0x88]
  60a043:	mov    eax,DWORD PTR [rax+0x4dc]
  60a049:	mov    ecx,eax
  60a04b:	imul   ecx,DWORD PTR [rbp-0x14]
  60a04f:	mov    edx,0x51eb851f
  60a054:	mov    eax,ecx
  60a056:	imul   edx
  60a058:	sar    edx,0x5
  60a05b:	mov    eax,ecx
  60a05d:	sar    eax,0x1f
  60a060:	mov    ecx,edx
  60a062:	sub    ecx,eax
  60a064:	mov    eax,ecx
  60a066:	lea    eax,[rbx+rax*1]
  60a069:	add    DWORD PTR [rbp-0x58],eax
  60a06c:	mov    rax,QWORD PTR [rbp-0x88]
  60a073:	mov    ebx,DWORD PTR [rax+0x4d8]
  60a079:	mov    rax,QWORD PTR [rbp-0x88]
  60a080:	mov    eax,DWORD PTR [rax+0x4dc]
  60a086:	mov    ecx,eax
  60a088:	imul   ecx,DWORD PTR [rbp-0x14]
  60a08c:	mov    edx,0x51eb851f
  60a091:	mov    eax,ecx
  60a093:	imul   edx
  60a095:	sar    edx,0x5
  60a098:	mov    eax,ecx
  60a09a:	sar    eax,0x1f
  60a09d:	mov    ecx,edx
  60a09f:	sub    ecx,eax
  60a0a1:	mov    eax,ecx
  60a0a3:	lea    eax,[rbx+rax*1]
  60a0a6:	add    DWORD PTR [rbp-0x50],eax
  60a0a9:	mov    rax,QWORD PTR [rbp-0x88]
  60a0b0:	mov    eax,DWORD PTR [rax+0x574]
  60a0b6:	test   eax,eax
  60a0b8:	jle    0x60a0da
  60a0ba:	mov    rax,QWORD PTR [rbp-0x88]
  60a0c1:	mov    eax,DWORD PTR [rax+0x574]
  60a0c7:	add    DWORD PTR [rbp-0x58],eax
  60a0ca:	mov    rax,QWORD PTR [rbp-0x88]
  60a0d1:	mov    eax,DWORD PTR [rax+0x574]
  60a0d7:	add    DWORD PTR [rbp-0x50],eax
  60a0da:	mov    rax,QWORD PTR [rbp-0x88]
  60a0e1:	mov    eax,DWORD PTR [rax+0x578]
  60a0e7:	test   eax,eax
  60a0e9:	jle    0x60a10b
  60a0eb:	mov    rax,QWORD PTR [rbp-0x88]
  60a0f2:	mov    eax,DWORD PTR [rax+0x578]
  60a0f8:	sub    DWORD PTR [rbp-0x50],eax
  60a0fb:	mov    rax,QWORD PTR [rbp-0x88]
  60a102:	mov    eax,DWORD PTR [rax+0x578]
  60a108:	sub    DWORD PTR [rbp-0x58],eax
  60a10b:	mov    rax,QWORD PTR [rbp-0x88]
  60a112:	mov    eax,DWORD PTR [rax+0x6bc]
  60a118:	add    DWORD PTR [rbp-0x58],eax
  60a11b:	mov    rax,QWORD PTR [rbp-0x88]
  60a122:	mov    eax,DWORD PTR [rax+0x6c0]
  60a128:	add    DWORD PTR [rbp-0x50],eax
  60a12b:	mov    eax,0x0
  60a130:	cmp    DWORD PTR [rbp-0x58],0x0
  60a134:	cmovns eax,DWORD PTR [rbp-0x58]
  60a138:	mov    DWORD PTR [rbp-0x58],eax
  60a13b:	mov    eax,0x0
  60a140:	cmp    DWORD PTR [rbp-0x50],0x0
  60a144:	cmovns eax,DWORD PTR [rbp-0x50]
  60a148:	mov    DWORD PTR [rbp-0x50],eax
  60a14b:	mov    eax,DWORD PTR [rbp-0x58]
  60a14e:	mov    edi,eax
  60a150:	call   0x609af9
  60a155:	mov    DWORD PTR [rbp-0x58],eax
  60a158:	mov    eax,DWORD PTR [rbp-0x50]
  60a15b:	mov    edi,eax
  60a15d:	call   0x609af9
  60a162:	mov    DWORD PTR [rbp-0x50],eax
  60a165:	mov    rax,QWORD PTR [rbp-0x88]
  60a16c:	mov    eax,DWORD PTR [rax+0x54]
  60a16f:	cmp    eax,0x31
  60a172:	jg     0x60a1b2
  60a174:	mov    rax,QWORD PTR [rbp-0x88]
  60a17b:	mov    edx,DWORD PTR [rax+0x54]
  60a17e:	mov    rax,QWORD PTR [rbp-0x88]
  60a185:	mov    eax,DWORD PTR [rax+0x14c]
  60a18b:	add    eax,0x64
  60a18e:	mov    ecx,edx
  60a190:	imul   ecx,eax
  60a193:	mov    edx,0x51eb851f
  60a198:	mov    eax,ecx
  60a19a:	imul   edx
  60a19c:	sar    edx,0x6
  60a19f:	mov    eax,ecx
  60a1a1:	sar    eax,0x1f
  60a1a4:	mov    ecx,edx
  60a1a6:	sub    ecx,eax
  60a1a8:	mov    eax,ecx
  60a1aa:	mov    DWORD PTR [rbp-0x5c],eax
  60a1ad:	jmp    0x60a267
  60a1b2:	mov    rax,QWORD PTR [rbp-0x88]
  60a1b9:	mov    eax,DWORD PTR [rax+0x54]
  60a1bc:	cmp    eax,0x95
  60a1c1:	jg     0x60a20f
  60a1c3:	mov    rax,QWORD PTR [rbp-0x88]
  60a1ca:	mov    eax,DWORD PTR [rax+0x54]
  60a1cd:	sub    eax,0x32
  60a1d0:	lea    edx,[rax+0x3]
  60a1d3:	test   eax,eax
  60a1d5:	cmovs  eax,edx
  60a1d8:	sar    eax,0x2
  60a1db:	lea    edx,[rax+0x19]
  60a1de:	mov    rax,QWORD PTR [rbp-0x88]
  60a1e5:	mov    eax,DWORD PTR [rax+0x14c]
  60a1eb:	add    eax,0x64
  60a1ee:	mov    ecx,edx
  60a1f0:	imul   ecx,eax
  60a1f3:	mov    edx,0x51eb851f
  60a1f8:	mov    eax,ecx
  60a1fa:	imul   edx
  60a1fc:	sar    edx,0x5
  60a1ff:	mov    eax,ecx
  60a201:	sar    eax,0x1f
  60a204:	mov    ecx,edx
  60a206:	sub    ecx,eax
  60a208:	mov    eax,ecx
  60a20a:	mov    DWORD PTR [rbp-0x5c],eax
  60a20d:	jmp    0x60a267
  60a20f:	mov    rax,QWORD PTR [rbp-0x88]
  60a216:	mov    eax,DWORD PTR [rax+0x54]
  60a219:	lea    ecx,[rax-0x96]
  60a21f:	mov    edx,0x66666667
  60a224:	mov    eax,ecx
  60a226:	imul   edx
  60a228:	sar    edx,1
  60a22a:	mov    eax,ecx
  60a22c:	sar    eax,0x1f
  60a22f:	mov    ecx,edx
  60a231:	sub    ecx,eax
  60a233:	mov    eax,ecx
  60a235:	lea    edx,[rax+0x32]
  60a238:	mov    rax,QWORD PTR [rbp-0x88]
  60a23f:	mov    eax,DWORD PTR [rax+0x14c]
  60a245:	add    eax,0x64
  60a248:	mov    ecx,edx
  60a24a:	imul   ecx,eax
  60a24d:	mov    edx,0x51eb851f
  60a252:	mov    eax,ecx
  60a254:	imul   edx
  60a256:	sar    edx,0x5
  60a259:	mov    eax,ecx
  60a25b:	sar    eax,0x1f
  60a25e:	mov    ecx,edx
  60a260:	sub    ecx,eax
  60a262:	mov    eax,ecx
  60a264:	mov    DWORD PTR [rbp-0x5c],eax
  60a267:	mov    rax,QWORD PTR [rbp-0x88]
  60a26e:	mov    rax,QWORD PTR [rax+0xa90]
  60a275:	movzx  eax,BYTE PTR [rax+0xd4]
  60a27c:	test   al,al
  60a27e:	jne    0x60a283
  60a280:	sar    DWORD PTR [rbp-0x5c],1
  60a283:	mov    rax,QWORD PTR [rbp-0x88]
  60a28a:	mov    eax,DWORD PTR [rax+0x620]
  60a290:	test   eax,eax
  60a292:	je     0x60a2ed
  60a294:	mov    rax,QWORD PTR [rbp-0x88]
  60a29b:	mov    ebx,DWORD PTR [rax+0x8]
  60a29e:	mov    rax,QWORD PTR [rbp-0x88]
  60a2a5:	mov    edx,DWORD PTR [rax+0x4]
  60a2a8:	mov    rax,QWORD PTR [rbp-0x88]
  60a2af:	mov    eax,DWORD PTR [rax+0x620]
  60a2b5:	shr    eax,0x10
  60a2b8:	mov    ecx,edx
  60a2ba:	imul   ecx,eax
  60a2bd:	mov    edx,0x51eb851f
  60a2c2:	mov    eax,ecx
  60a2c4:	imul   edx
  60a2c6:	sar    edx,0x5
  60a2c9:	mov    eax,ecx
  60a2cb:	sar    eax,0x1f
  60a2ce:	mov    ecx,edx
  60a2d0:	sub    ecx,eax
  60a2d2:	mov    eax,ecx
  60a2d4:	cmp    ebx,eax
  60a2d6:	jge    0x60a2ed
  60a2d8:	mov    rax,QWORD PTR [rbp-0x88]
  60a2df:	mov    eax,DWORD PTR [rax+0x620]
  60a2e5:	and    eax,0xffff
  60a2ea:	add    DWORD PTR [rbp-0x58],eax
  60a2ed:	mov    rax,QWORD PTR [rbp-0x88]
  60a2f4:	mov    eax,DWORD PTR [rax+0x1ec]
  60a2fa:	add    eax,0x64
  60a2fd:	mov    ecx,eax
  60a2ff:	imul   ecx,DWORD PTR [rbp-0x5c]
  60a303:	mov    edx,0x51eb851f
  60a308:	mov    eax,ecx
  60a30a:	imul   edx
  60a30c:	sar    edx,0x5
  60a30f:	mov    eax,ecx
  60a311:	sar    eax,0x1f
  60a314:	sub    edx,eax
  60a316:	mov    rax,QWORD PTR [rbp-0x88]
  60a31d:	mov    eax,DWORD PTR [rax+0x74]
  60a320:	lea    eax,[rdx+rax*1]
  60a323:	mov    DWORD PTR [rbp-0x5c],eax
  60a326:	mov    rax,QWORD PTR [rbp-0x88]
  60a32d:	mov    eax,DWORD PTR [rax+0x1e4]
  60a333:	add    eax,0x64
  60a336:	mov    ecx,eax
  60a338:	imul   ecx,DWORD PTR [rbp-0x58]
  60a33c:	mov    edx,0x51eb851f
  60a341:	mov    eax,ecx
  60a343:	imul   edx
  60a345:	sar    edx,0x5
  60a348:	mov    eax,ecx
  60a34a:	sar    eax,0x1f
  60a34d:	sub    edx,eax
  60a34f:	mov    rax,QWORD PTR [rbp-0x88]
  60a356:	mov    eax,DWORD PTR [rax+0x1dc]
  60a35c:	add    edx,eax
  60a35e:	mov    rax,QWORD PTR [rbp-0x88]
  60a365:	mov    eax,DWORD PTR [rax+0x2a0]
  60a36b:	sar    eax,0x6
  60a36e:	cmp    eax,0x3
  60a371:	jne    0x60a382
  60a373:	mov    rax,QWORD PTR [rbp-0x88]
  60a37a:	mov    eax,DWORD PTR [rax+0x2c0]
  60a380:	jmp    0x60a387
  60a382:	mov    eax,0x0
  60a387:	mov    ecx,edx
  60a389:	sub    ecx,eax
  60a38b:	mov    eax,ecx
  60a38d:	mov    DWORD PTR [rbp-0x58],eax
  60a390:	mov    rax,QWORD PTR [rbp-0x88]
  60a397:	mov    eax,DWORD PTR [rax+0x50]
  60a39a:	cmp    eax,0x31
  60a39d:	jg     0x60a3e9
  60a39f:	mov    rax,QWORD PTR [rbp-0x88]
  60a3a6:	mov    eax,DWORD PTR [rax+0x50]
  60a3a9:	mov    edx,eax
  60a3ab:	shr    edx,0x1f
  60a3ae:	lea    eax,[rdx+rax*1]
  60a3b1:	sar    eax,1
  60a3b3:	mov    edx,eax
  60a3b5:	mov    rax,QWORD PTR [rbp-0x88]
  60a3bc:	mov    eax,DWORD PTR [rax+0x15c]
  60a3c2:	add    eax,0x64
  60a3c5:	mov    ecx,edx
  60a3c7:	imul   ecx,eax
  60a3ca:	mov    edx,0x51eb851f
  60a3cf:	mov    eax,ecx
  60a3d1:	imul   edx
  60a3d3:	sar    edx,0x5
  60a3d6:	mov    eax,ecx
  60a3d8:	sar    eax,0x1f
  60a3db:	mov    ecx,edx
  60a3dd:	sub    ecx,eax
  60a3df:	mov    eax,ecx
  60a3e1:	mov    DWORD PTR [rbp-0x54],eax
  60a3e4:	jmp    0x60a49e
  60a3e9:	mov    rax,QWORD PTR [rbp-0x88]
  60a3f0:	mov    eax,DWORD PTR [rax+0x50]
  60a3f3:	cmp    eax,0x95
  60a3f8:	jg     0x60a446
  60a3fa:	mov    rax,QWORD PTR [rbp-0x88]
  60a401:	mov    eax,DWORD PTR [rax+0x50]
  60a404:	sub    eax,0x32
  60a407:	lea    edx,[rax+0x3]
  60a40a:	test   eax,eax
  60a40c:	cmovs  eax,edx
  60a40f:	sar    eax,0x2
  60a412:	lea    edx,[rax+0x19]
  60a415:	mov    rax,QWORD PTR [rbp-0x88]
  60a41c:	mov    eax,DWORD PTR [rax+0x15c]
  60a422:	add    eax,0x64
  60a425:	mov    ecx,edx
  60a427:	imul   ecx,eax
  60a42a:	mov    edx,0x51eb851f
  60a42f:	mov    eax,ecx
  60a431:	imul   edx
  60a433:	sar    edx,0x5
  60a436:	mov    eax,ecx
  60a438:	sar    eax,0x1f
  60a43b:	mov    ecx,edx
  60a43d:	sub    ecx,eax
  60a43f:	mov    eax,ecx
  60a441:	mov    DWORD PTR [rbp-0x54],eax
  60a444:	jmp    0x60a49e
  60a446:	mov    rax,QWORD PTR [rbp-0x88]
  60a44d:	mov    eax,DWORD PTR [rax+0x50]
  60a450:	lea    ecx,[rax-0x96]
  60a456:	mov    edx,0x66666667
  60a45b:	mov    eax,ecx
  60a45d:	imul   edx
  60a45f:	sar    edx,1
  60a461:	mov    eax,ecx
  60a463:	sar    eax,0x1f
  60a466:	mov    ecx,edx
  60a468:	sub    ecx,eax
  60a46a:	mov    eax,ecx
  60a46c:	lea    edx,[rax+0x32]
  60a46f:	mov    rax,QWORD PTR [rbp-0x88]
  60a476:	mov    eax,DWORD PTR [rax+0x15c]
  60a47c:	add    eax,0x64
  60a47f:	mov    ecx,edx
  60a481:	imul   ecx,eax
  60a484:	mov    edx,0x51eb851f
  60a489:	mov    eax,ecx
  60a48b:	imul   edx
  60a48d:	sar    edx,0x5
  60a490:	mov    eax,ecx
  60a492:	sar    eax,0x1f
  60a495:	mov    ecx,edx
  60a497:	sub    ecx,eax
  60a499:	mov    eax,ecx
  60a49b:	mov    DWORD PTR [rbp-0x54],eax
  60a49e:	mov    rax,QWORD PTR [rbp-0x88]
  60a4a5:	mov    rax,QWORD PTR [rax+0xa90]
  60a4ac:	movzx  eax,BYTE PTR [rax+0xd4]
  60a4b3:	test   al,al
  60a4b5:	jne    0x60a4ba
  60a4b7:	sar    DWORD PTR [rbp-0x54],1
  60a4ba:	mov    rax,QWORD PTR [rbp-0x88]
  60a4c1:	mov    eax,DWORD PTR [rax+0x624]
  60a4c7:	test   eax,eax
  60a4c9:	je     0x60a524
  60a4cb:	mov    rax,QWORD PTR [rbp-0x88]
  60a4d2:	mov    ebx,DWORD PTR [rax+0x8]
  60a4d5:	mov    rax,QWORD PTR [rbp-0x88]
  60a4dc:	mov    edx,DWORD PTR [rax+0x4]
  60a4df:	mov    rax,QWORD PTR [rbp-0x88]
  60a4e6:	mov    eax,DWORD PTR [rax+0x624]
  60a4ec:	shr    eax,0x10
  60a4ef:	mov    ecx,edx
  60a4f1:	imul   ecx,eax
  60a4f4:	mov    edx,0x51eb851f
  60a4f9:	mov    eax,ecx
  60a4fb:	imul   edx
  60a4fd:	sar    edx,0x5
  60a500:	mov    eax,ecx
  60a502:	sar    eax,0x1f
  60a505:	mov    ecx,edx
  60a507:	sub    ecx,eax
  60a509:	mov    eax,ecx
  60a50b:	cmp    ebx,eax
  60a50d:	jge    0x60a524
  60a50f:	mov    rax,QWORD PTR [rbp-0x88]
  60a516:	mov    eax,DWORD PTR [rax+0x624]
  60a51c:	and    eax,0xffff
  60a521:	add    DWORD PTR [rbp-0x50],eax
  60a524:	mov    rax,QWORD PTR [rbp-0x88]
  60a52b:	mov    eax,DWORD PTR [rax+0x1e8]
  60a531:	add    eax,0x64
  60a534:	mov    ecx,eax
  60a536:	imul   ecx,DWORD PTR [rbp-0x54]
  60a53a:	mov    edx,0x51eb851f
  60a53f:	mov    eax,ecx
  60a541:	imul   edx
  60a543:	sar    edx,0x5
  60a546:	mov    eax,ecx
  60a548:	sar    eax,0x1f
  60a54b:	sub    edx,eax
  60a54d:	mov    rax,QWORD PTR [rbp-0x88]
  60a554:	mov    eax,DWORD PTR [rax+0x70]
  60a557:	lea    eax,[rdx+rax*1]
  60a55a:	mov    DWORD PTR [rbp-0x54],eax
  60a55d:	mov    rax,QWORD PTR [rbp-0x88]
  60a564:	mov    eax,DWORD PTR [rax+0x1e0]
  60a56a:	add    eax,0x64
  60a56d:	mov    ecx,eax
  60a56f:	imul   ecx,DWORD PTR [rbp-0x50]
  60a573:	mov    edx,0x51eb851f
  60a578:	mov    eax,ecx
  60a57a:	imul   edx
  60a57c:	sar    edx,0x5
  60a57f:	mov    eax,ecx
  60a581:	sar    eax,0x1f
  60a584:	sub    edx,eax
  60a586:	mov    rax,QWORD PTR [rbp-0x88]
  60a58d:	mov    eax,DWORD PTR [rax+0x1d8]
  60a593:	add    edx,eax
  60a595:	mov    rax,QWORD PTR [rbp-0x88]
  60a59c:	mov    eax,DWORD PTR [rax+0x2a0]
  60a5a2:	sar    eax,0x6
  60a5a5:	cmp    eax,0x3
  60a5a8:	jne    0x60a5b9
  60a5aa:	mov    rax,QWORD PTR [rbp-0x88]
  60a5b1:	mov    eax,DWORD PTR [rax+0x2c0]
  60a5b7:	jmp    0x60a5be
  60a5b9:	mov    eax,0x0
  60a5be:	mov    ecx,edx
  60a5c0:	sub    ecx,eax
  60a5c2:	mov    eax,ecx
  60a5c4:	mov    DWORD PTR [rbp-0x50],eax
  60a5c7:	cmp    DWORD PTR [rbp-0x5c],0x0
  60a5cb:	jns    0x60a5d4
  60a5cd:	mov    DWORD PTR [rbp-0x5c],0x0
  60a5d4:	cmp    DWORD PTR [rbp-0x58],0x0
  60a5d8:	jns    0x60a5e3
  60a5da:	mov    DWORD PTR [rbp-0x58],0x0
  60a5e1:	jmp    0x60a5f0
  60a5e3:	cmp    DWORD PTR [rbp-0x58],0x5a
  60a5e7:	jle    0x60a5f0
  60a5e9:	mov    DWORD PTR [rbp-0x58],0x5a
  60a5f0:	cmp    DWORD PTR [rbp-0x54],0x0
  60a5f4:	jns    0x60a5fd
  60a5f6:	mov    DWORD PTR [rbp-0x54],0x0
  60a5fd:	cmp    DWORD PTR [rbp-0x50],0x0
  60a601:	jns    0x60a60c
  60a603:	mov    DWORD PTR [rbp-0x50],0x0
  60a60a:	jmp    0x60a619
  60a60c:	cmp    DWORD PTR [rbp-0x50],0x5a
  60a610:	jle    0x60a619
  60a612:	mov    DWORD PTR [rbp-0x50],0x5a
  60a619:	mov    rax,QWORD PTR [rbp-0x88]
  60a620:	mov    edx,DWORD PTR [rbp-0x5c]
  60a623:	mov    DWORD PTR [rax+0x6c],edx
  60a626:	mov    rax,QWORD PTR [rbp-0x88]
  60a62d:	mov    rax,QWORD PTR [rax+0xa90]
  60a634:	mov    esi,0x7
  60a639:	mov    rdi,rax
  60a63c:	call   0x4d4906
  60a641:	test   eax,eax
  60a643:	je     0x60a654
  60a645:	mov    rax,QWORD PTR [rbp-0x88]
  60a64c:	mov    eax,DWORD PTR [rax+0x4b4]
  60a652:	jmp    0x60a659
  60a654:	mov    eax,0x0
  60a659:	mov    edx,eax
  60a65b:	add    edx,DWORD PTR [rbp-0x58]
  60a65e:	mov    rax,QWORD PTR [rbp-0x88]
  60a665:	mov    DWORD PTR [rax+0x278],edx
  60a66b:	mov    rax,QWORD PTR [rbp-0x88]
  60a672:	mov    edx,DWORD PTR [rbp-0x54]
  60a675:	mov    DWORD PTR [rax+0x68],edx
  60a678:	mov    rax,QWORD PTR [rbp-0x88]
  60a67f:	mov    rax,QWORD PTR [rax+0xa90]
  60a686:	mov    esi,0x7
  60a68b:	mov    rdi,rax
  60a68e:	call   0x4d4906
  60a693:	test   eax,eax
  60a695:	je     0x60a6a6
  60a697:	mov    rax,QWORD PTR [rbp-0x88]
  60a69e:	mov    eax,DWORD PTR [rax+0x4b4]
  60a6a4:	jmp    0x60a6ab
  60a6a6:	mov    eax,0x0
  60a6ab:	mov    edx,eax
  60a6ad:	add    edx,DWORD PTR [rbp-0x50]
  60a6b0:	mov    rax,QWORD PTR [rbp-0x88]
  60a6b7:	mov    DWORD PTR [rax+0x274],edx
  60a6bd:	mov    rax,QWORD PTR [rbp-0x88]
  60a6c4:	mov    edx,DWORD PTR [rbp-0x4c]
  60a6c7:	mov    DWORD PTR [rax+0x26c],edx
  60a6cd:	nop
  60a6ce:	add    rsp,0x88
  60a6d5:	pop    rbx
  60a6d6:	leave
  60a6d7:	ret


# ARCHIVE ENTRY: evidence/function-60fc44.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

000000000060fc44 <.data+0x20fc44>:
  60fc44:	push   rbp
  60fc45:	mov    rbp,rsp
  60fc48:	push   r13
  60fc4a:	push   r12
  60fc4c:	push   rbx
  60fc4d:	sub    rsp,0x38
  60fc51:	mov    QWORD PTR [rbp-0x48],rdi
  60fc55:	lea    rax,[rip+0x1f55404]        # 0x2565060
  60fc5c:	movzx  eax,BYTE PTR [rax]
  60fc5f:	test   al,al
  60fc61:	jne    0x60fcc7
  60fc63:	lea    rdi,[rip+0x1f553f6]        # 0x2565060
  60fc6a:	call   0x44b2f8
  60fc6f:	test   eax,eax
  60fc71:	setne  al
  60fc74:	test   al,al
  60fc76:	je     0x60fcc7
  60fc78:	mov    ebx,0x0
  60fc7d:	call   0xd28628
  60fc82:	mov    esi,0xe
  60fc87:	mov    rdi,rax
  60fc8a:	call   0xd28e44
  60fc8f:	mov    DWORD PTR [rip+0x1f55457],eax        # 0x25650ec
  60fc95:	lea    rdi,[rip+0x1f553c4]        # 0x2565060
  60fc9c:	call   0x44b648
  60fca1:	jmp    0x60fcc7
  60fca3:	mov    r12d,edx
  60fca6:	mov    r13,rax
  60fca9:	test   bl,bl
  60fcab:	jne    0x60fcb9
  60fcad:	lea    rdi,[rip+0x1f553ac]        # 0x2565060
  60fcb4:	call   0x44b418
  60fcb9:	mov    rax,r13
  60fcbc:	movsxd rdx,r12d
  60fcbf:	mov    rdi,rax
  60fcc2:	call   0x44b828
  60fcc7:	lea    rax,[rip+0x1f5539a]        # 0x2565068
  60fcce:	movzx  eax,BYTE PTR [rax]
  60fcd1:	test   al,al
  60fcd3:	jne    0x60fd39
  60fcd5:	lea    rdi,[rip+0x1f5538c]        # 0x2565068
  60fcdc:	call   0x44b2f8
  60fce1:	test   eax,eax
  60fce3:	setne  al
  60fce6:	test   al,al
  60fce8:	je     0x60fd39
  60fcea:	mov    ebx,0x0
  60fcef:	call   0xd28628
  60fcf4:	mov    esi,0xf
  60fcf9:	mov    rdi,rax
  60fcfc:	call   0xd28e44
  60fd01:	mov    DWORD PTR [rip+0x1f553e9],eax        # 0x25650f0
  60fd07:	lea    rdi,[rip+0x1f5535a]        # 0x2565068
  60fd0e:	call   0x44b648
  60fd13:	jmp    0x60fd39
  60fd15:	mov    r12d,edx
  60fd18:	mov    r13,rax
  60fd1b:	test   bl,bl
  60fd1d:	jne    0x60fd2b
  60fd1f:	lea    rdi,[rip+0x1f55342]        # 0x2565068
  60fd26:	call   0x44b418
  60fd2b:	mov    rax,r13
  60fd2e:	movsxd rdx,r12d
  60fd31:	mov    rdi,rax
  60fd34:	call   0x44b828
  60fd39:	lea    rax,[rip+0x1f55330]        # 0x2565070
  60fd40:	movzx  eax,BYTE PTR [rax]
  60fd43:	test   al,al
  60fd45:	jne    0x60fdab
  60fd47:	lea    rdi,[rip+0x1f55322]        # 0x2565070
  60fd4e:	call   0x44b2f8
  60fd53:	test   eax,eax
  60fd55:	setne  al
  60fd58:	test   al,al
  60fd5a:	je     0x60fdab
  60fd5c:	mov    ebx,0x0
  60fd61:	call   0xd28628
  60fd66:	mov    esi,0x10
  60fd6b:	mov    rdi,rax
  60fd6e:	call   0xd28e44
  60fd73:	mov    DWORD PTR [rip+0x1f5537b],eax        # 0x25650f4
  60fd79:	lea    rdi,[rip+0x1f552f0]        # 0x2565070
  60fd80:	call   0x44b648
  60fd85:	jmp    0x60fdab
  60fd87:	mov    r12d,edx
  60fd8a:	mov    r13,rax
  60fd8d:	test   bl,bl
  60fd8f:	jne    0x60fd9d
  60fd91:	lea    rdi,[rip+0x1f552d8]        # 0x2565070
  60fd98:	call   0x44b418
  60fd9d:	mov    rax,r13
  60fda0:	movsxd rdx,r12d
  60fda3:	mov    rdi,rax
  60fda6:	call   0x44b828
  60fdab:	lea    rax,[rip+0x1f552c6]        # 0x2565078
  60fdb2:	movzx  eax,BYTE PTR [rax]
  60fdb5:	test   al,al
  60fdb7:	jne    0x60fe1d
  60fdb9:	lea    rdi,[rip+0x1f552b8]        # 0x2565078
  60fdc0:	call   0x44b2f8
  60fdc5:	test   eax,eax
  60fdc7:	setne  al
  60fdca:	test   al,al
  60fdcc:	je     0x60fe1d
  60fdce:	mov    ebx,0x0
  60fdd3:	call   0xd28628
  60fdd8:	mov    esi,0x11
  60fddd:	mov    rdi,rax
  60fde0:	call   0xd28e44
  60fde5:	mov    DWORD PTR [rip+0x1f5530d],eax        # 0x25650f8
  60fdeb:	lea    rdi,[rip+0x1f55286]        # 0x2565078
  60fdf2:	call   0x44b648
  60fdf7:	jmp    0x60fe1d
  60fdf9:	mov    r12d,edx
  60fdfc:	mov    r13,rax
  60fdff:	test   bl,bl
  60fe01:	jne    0x60fe0f
  60fe03:	lea    rdi,[rip+0x1f5526e]        # 0x2565078
  60fe0a:	call   0x44b418
  60fe0f:	mov    rax,r13
  60fe12:	movsxd rdx,r12d
  60fe15:	mov    rdi,rax
  60fe18:	call   0x44b828
  60fe1d:	lea    rax,[rip+0x1f5525c]        # 0x2565080
  60fe24:	movzx  eax,BYTE PTR [rax]
  60fe27:	test   al,al
  60fe29:	jne    0x60fe8f
  60fe2b:	lea    rdi,[rip+0x1f5524e]        # 0x2565080
  60fe32:	call   0x44b2f8
  60fe37:	test   eax,eax
  60fe39:	setne  al
  60fe3c:	test   al,al
  60fe3e:	je     0x60fe8f
  60fe40:	mov    ebx,0x0
  60fe45:	call   0xd28628
  60fe4a:	mov    esi,0x12
  60fe4f:	mov    rdi,rax
  60fe52:	call   0xd28e44
  60fe57:	mov    DWORD PTR [rip+0x1f5529f],eax        # 0x25650fc
  60fe5d:	lea    rdi,[rip+0x1f5521c]        # 0x2565080
  60fe64:	call   0x44b648
  60fe69:	jmp    0x60fe8f
  60fe6b:	mov    r12d,edx
  60fe6e:	mov    r13,rax
  60fe71:	test   bl,bl
  60fe73:	jne    0x60fe81
  60fe75:	lea    rdi,[rip+0x1f55204]        # 0x2565080
  60fe7c:	call   0x44b418
  60fe81:	mov    rax,r13
  60fe84:	movsxd rdx,r12d
  60fe87:	mov    rdi,rax
  60fe8a:	call   0x44b828
  60fe8f:	lea    rax,[rip+0x1f551f2]        # 0x2565088
  60fe96:	movzx  eax,BYTE PTR [rax]
  60fe99:	test   al,al
  60fe9b:	jne    0x60ff01
  60fe9d:	lea    rdi,[rip+0x1f551e4]        # 0x2565088
  60fea4:	call   0x44b2f8
  60fea9:	test   eax,eax
  60feab:	setne  al
  60feae:	test   al,al
  60feb0:	je     0x60ff01
  60feb2:	mov    ebx,0x0
  60feb7:	call   0xd28628
  60febc:	mov    esi,0x13
  60fec1:	mov    rdi,rax
  60fec4:	call   0xd28e44
  60fec9:	mov    DWORD PTR [rip+0x1f55231],eax        # 0x2565100
  60fecf:	lea    rdi,[rip+0x1f551b2]        # 0x2565088
  60fed6:	call   0x44b648
  60fedb:	jmp    0x60ff01
  60fedd:	mov    r12d,edx
  60fee0:	mov    r13,rax
  60fee3:	test   bl,bl
  60fee5:	jne    0x60fef3
  60fee7:	lea    rdi,[rip+0x1f5519a]        # 0x2565088
  60feee:	call   0x44b418
  60fef3:	mov    rax,r13
  60fef6:	movsxd rdx,r12d
  60fef9:	mov    rdi,rax
  60fefc:	call   0x44b828
  60ff01:	lea    rax,[rip+0x1f55188]        # 0x2565090
  60ff08:	movzx  eax,BYTE PTR [rax]
  60ff0b:	test   al,al
  60ff0d:	jne    0x60ff73
  60ff0f:	lea    rdi,[rip+0x1f5517a]        # 0x2565090
  60ff16:	call   0x44b2f8
  60ff1b:	test   eax,eax
  60ff1d:	setne  al
  60ff20:	test   al,al
  60ff22:	je     0x60ff73
  60ff24:	mov    ebx,0x0
  60ff29:	call   0xd28628
  60ff2e:	mov    esi,0x14
  60ff33:	mov    rdi,rax
  60ff36:	call   0xd28e44
  60ff3b:	mov    DWORD PTR [rip+0x1f551c3],eax        # 0x2565104
  60ff41:	lea    rdi,[rip+0x1f55148]        # 0x2565090
  60ff48:	call   0x44b648
  60ff4d:	jmp    0x60ff73
  60ff4f:	mov    r12d,edx
  60ff52:	mov    r13,rax
  60ff55:	test   bl,bl
  60ff57:	jne    0x60ff65
  60ff59:	lea    rdi,[rip+0x1f55130]        # 0x2565090
  60ff60:	call   0x44b418
  60ff65:	mov    rax,r13
  60ff68:	movsxd rdx,r12d
  60ff6b:	mov    rdi,rax
  60ff6e:	call   0x44b828
  60ff73:	mov    DWORD PTR [rbp-0x34],0x0
  60ff7a:	mov    rax,QWORD PTR [rbp-0x48]
  60ff7e:	mov    rax,QWORD PTR [rax+0xa90]
  60ff85:	mov    rdi,rax
  60ff88:	call   0x5ffb94
  60ff8d:	mov    QWORD PTR [rbp-0x30],rax
  60ff91:	cmp    QWORD PTR [rbp-0x30],0x0
  60ff96:	je     0x61019b
  60ff9c:	mov    eax,0x0
  60ffa1:	mov    DWORD PTR [rbp-0x24],eax
  60ffa4:	mov    rax,QWORD PTR [rbp-0x30]
  60ffa8:	add    rax,0x268
  60ffae:	mov    rdi,rax
  60ffb1:	call   0xadd282
  60ffb6:	mov    edx,DWORD PTR [rip+0x1f55130]        # 0x25650ec
  60ffbc:	imul   eax,edx
  60ffbf:	cvtsi2sd xmm0,eax
  60ffc3:	movsd  xmm1,QWORD PTR [rip+0xd8e285]        # 0x139e250
  60ffcb:	divsd  xmm0,xmm1
  60ffcf:	unpcklpd xmm0,xmm0
  60ffd3:	cvtpd2ps xmm0,xmm0
  60ffd7:	movss  xmm1,DWORD PTR [rbp-0x24]
  60ffdc:	addss  xmm0,xmm1
  60ffe0:	movss  DWORD PTR [rbp-0x24],xmm0
  60ffe5:	mov    rax,QWORD PTR [rbp-0x48]
  60ffe9:	mov    rax,QWORD PTR [rax+0xa90]
  60fff0:	movzx  eax,WORD PTR [rax+0xd6]
  60fff7:	cwde
  60fff8:	lea    edx,[rax+0x1]
  60fffb:	mov    eax,DWORD PTR [rip+0x1f550ef]        # 0x25650f0
  610001:	imul   eax,edx
  610004:	cvtsi2sd xmm0,eax
  610008:	movsd  xmm1,QWORD PTR [rip+0xd8e240]        # 0x139e250
  610010:	divsd  xmm0,xmm1
  610014:	unpcklpd xmm0,xmm0
  610018:	cvtpd2ps xmm0,xmm0
  61001c:	movss  xmm1,DWORD PTR [rbp-0x24]
  610021:	addss  xmm0,xmm1
  610025:	movss  DWORD PTR [rbp-0x24],xmm0
  61002a:	mov    rax,QWORD PTR [rbp-0x48]
  61002e:	mov    esi,0x12
  610033:	mov    rdi,rax
  610036:	call   0x4d483a
  61003b:	mov    edx,DWORD PTR [rip+0x1f550b3]        # 0x25650f4
  610041:	imul   eax,edx
  610044:	cvtsi2sd xmm0,eax
  610048:	movsd  xmm1,QWORD PTR [rip+0xd8e200]        # 0x139e250
  610050:	divsd  xmm0,xmm1
  610054:	unpcklpd xmm0,xmm0
  610058:	cvtpd2ps xmm0,xmm0
  61005c:	movss  xmm1,DWORD PTR [rbp-0x24]
  610061:	addss  xmm0,xmm1
  610065:	movss  DWORD PTR [rbp-0x24],xmm0
  61006a:	mov    rax,QWORD PTR [rbp-0x48]
  61006e:	mov    esi,0x13
  610073:	mov    rdi,rax
  610076:	call   0x4d483a
  61007b:	mov    edx,DWORD PTR [rip+0x1f55077]        # 0x25650f8
  610081:	imul   eax,edx
  610084:	cvtsi2sd xmm0,eax
  610088:	movsd  xmm1,QWORD PTR [rip+0xd8e1c0]        # 0x139e250
  610090:	divsd  xmm0,xmm1
  610094:	unpcklpd xmm0,xmm0
  610098:	cvtpd2ps xmm0,xmm0
  61009c:	movss  xmm1,DWORD PTR [rbp-0x24]
  6100a1:	addss  xmm0,xmm1
  6100a5:	movss  DWORD PTR [rbp-0x24],xmm0
  6100aa:	mov    rax,QWORD PTR [rbp-0x48]
  6100ae:	mov    esi,0x14
  6100b3:	mov    rdi,rax
  6100b6:	call   0x4d483a
  6100bb:	mov    edx,DWORD PTR [rip+0x1f5503b]        # 0x25650fc
  6100c1:	imul   eax,edx
  6100c4:	cvtsi2sd xmm0,eax
  6100c8:	movsd  xmm1,QWORD PTR [rip+0xd8e180]        # 0x139e250
  6100d0:	divsd  xmm0,xmm1
  6100d4:	unpcklpd xmm0,xmm0
  6100d8:	cvtpd2ps xmm0,xmm0
  6100dc:	movss  xmm1,DWORD PTR [rbp-0x24]
  6100e1:	addss  xmm0,xmm1
  6100e5:	movss  DWORD PTR [rbp-0x24],xmm0
  6100ea:	mov    rax,QWORD PTR [rbp-0x48]
  6100ee:	mov    esi,0x15
  6100f3:	mov    rdi,rax
  6100f6:	call   0x4d483a
  6100fb:	mov    edx,DWORD PTR [rip+0x1f54fff]        # 0x2565100
  610101:	imul   eax,edx
  610104:	cvtsi2sd xmm0,eax
  610108:	movsd  xmm1,QWORD PTR [rip+0xd8e140]        # 0x139e250
  610110:	divsd  xmm0,xmm1
  610114:	unpcklpd xmm0,xmm0
  610118:	cvtpd2ps xmm0,xmm0
  61011c:	movss  xmm1,DWORD PTR [rbp-0x24]
  610121:	addss  xmm0,xmm1
  610125:	movss  DWORD PTR [rbp-0x24],xmm0
  61012a:	mov    rax,QWORD PTR [rbp-0x48]
  61012e:	mov    esi,0x16
  610133:	mov    rdi,rax
  610136:	call   0x4d483a
  61013b:	mov    edx,DWORD PTR [rip+0x1f54fc3]        # 0x2565104
  610141:	imul   eax,edx
  610144:	cvtsi2sd xmm0,eax
  610148:	movsd  xmm1,QWORD PTR [rip+0xd8e100]        # 0x139e250
  610150:	divsd  xmm0,xmm1
  610154:	unpcklpd xmm0,xmm0
  610158:	cvtpd2ps xmm0,xmm0
  61015c:	movss  xmm1,DWORD PTR [rbp-0x24]
  610161:	addss  xmm0,xmm1
  610165:	movss  DWORD PTR [rbp-0x24],xmm0
  61016a:	mov    rax,QWORD PTR [rbp-0x48]
  61016e:	mov    esi,0x1d0
  610173:	mov    rdi,rax
  610176:	call   0x4d483a
  61017b:	cvtsi2ss xmm0,eax
  61017f:	movss  xmm1,DWORD PTR [rbp-0x24]
  610184:	addss  xmm0,xmm1
  610188:	movss  DWORD PTR [rbp-0x24],xmm0
  61018d:	movss  xmm0,DWORD PTR [rbp-0x24]
  610192:	cvttss2si eax,xmm0
  610196:	mov    DWORD PTR [rbp-0x34],eax
  610199:	jmp    0x6101c3
  61019b:	mov    rax,QWORD PTR [rbp-0x48]
  61019f:	mov    esi,0x1d0
  6101a4:	mov    rdi,rax
  6101a7:	call   0x4d483a
  6101ac:	add    DWORD PTR [rbp-0x34],eax
  6101af:	mov    rax,QWORD PTR [rbp-0x48]
  6101b3:	mov    esi,0x30
  6101b8:	mov    rdi,rax
  6101bb:	call   0x4d483a
  6101c0:	add    DWORD PTR [rbp-0x34],eax
  6101c3:	mov    edx,DWORD PTR [rbp-0x34]
  6101c6:	mov    rax,QWORD PTR [rbp-0x48]
  6101ca:	mov    ecx,0x0
  6101cf:	mov    esi,0x1d8
  6101d4:	mov    rdi,rax
  6101d7:	call   0x60abe0
  6101dc:	add    rsp,0x38
  6101e0:	pop    rbx
  6101e1:	pop    r12
  6101e3:	pop    r13
  6101e5:	leave
  6101e6:	ret
  6101e7:	nop


# ARCHIVE ENTRY: evidence/function-6101e8.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000006101e8 <.data+0x2101e8>:
  6101e8:	push   rbp
  6101e9:	mov    rbp,rsp
  6101ec:	push   r13
  6101ee:	push   r12
  6101f0:	push   rbx
  6101f1:	sub    rsp,0x38
  6101f5:	mov    QWORD PTR [rbp-0x48],rdi
  6101f9:	lea    rax,[rip+0x1f54e98]        # 0x2565098
  610200:	movzx  eax,BYTE PTR [rax]
  610203:	test   al,al
  610205:	jne    0x61026b
  610207:	lea    rdi,[rip+0x1f54e8a]        # 0x2565098
  61020e:	call   0x44b2f8
  610213:	test   eax,eax
  610215:	setne  al
  610218:	test   al,al
  61021a:	je     0x61026b
  61021c:	mov    ebx,0x0
  610221:	call   0xd28628
  610226:	mov    esi,0x15
  61022b:	mov    rdi,rax
  61022e:	call   0xd28e44
  610233:	mov    DWORD PTR [rip+0x1f54e97],eax        # 0x25650d0
  610239:	lea    rdi,[rip+0x1f54e58]        # 0x2565098
  610240:	call   0x44b648
  610245:	jmp    0x61026b
  610247:	mov    r12d,edx
  61024a:	mov    r13,rax
  61024d:	test   bl,bl
  61024f:	jne    0x61025d
  610251:	lea    rdi,[rip+0x1f54e40]        # 0x2565098
  610258:	call   0x44b418
  61025d:	mov    rax,r13
  610260:	movsxd rdx,r12d
  610263:	mov    rdi,rax
  610266:	call   0x44b828
  61026b:	lea    rax,[rip+0x1f54e2e]        # 0x25650a0
  610272:	movzx  eax,BYTE PTR [rax]
  610275:	test   al,al
  610277:	jne    0x6102dd
  610279:	lea    rdi,[rip+0x1f54e20]        # 0x25650a0
  610280:	call   0x44b2f8
  610285:	test   eax,eax
  610287:	setne  al
  61028a:	test   al,al
  61028c:	je     0x6102dd
  61028e:	mov    ebx,0x0
  610293:	call   0xd28628
  610298:	mov    esi,0x16
  61029d:	mov    rdi,rax
  6102a0:	call   0xd28e44
  6102a5:	mov    DWORD PTR [rip+0x1f54e29],eax        # 0x25650d4
  6102ab:	lea    rdi,[rip+0x1f54dee]        # 0x25650a0
  6102b2:	call   0x44b648
  6102b7:	jmp    0x6102dd
  6102b9:	mov    r12d,edx
  6102bc:	mov    r13,rax
  6102bf:	test   bl,bl
  6102c1:	jne    0x6102cf
  6102c3:	lea    rdi,[rip+0x1f54dd6]        # 0x25650a0
  6102ca:	call   0x44b418
  6102cf:	mov    rax,r13
  6102d2:	movsxd rdx,r12d
  6102d5:	mov    rdi,rax
  6102d8:	call   0x44b828
  6102dd:	lea    rax,[rip+0x1f54dc4]        # 0x25650a8
  6102e4:	movzx  eax,BYTE PTR [rax]
  6102e7:	test   al,al
  6102e9:	jne    0x61034f
  6102eb:	lea    rdi,[rip+0x1f54db6]        # 0x25650a8
  6102f2:	call   0x44b2f8
  6102f7:	test   eax,eax
  6102f9:	setne  al
  6102fc:	test   al,al
  6102fe:	je     0x61034f
  610300:	mov    ebx,0x0
  610305:	call   0xd28628
  61030a:	mov    esi,0x17
  61030f:	mov    rdi,rax
  610312:	call   0xd28e44
  610317:	mov    DWORD PTR [rip+0x1f54dbb],eax        # 0x25650d8
  61031d:	lea    rdi,[rip+0x1f54d84]        # 0x25650a8
  610324:	call   0x44b648
  610329:	jmp    0x61034f
  61032b:	mov    r12d,edx
  61032e:	mov    r13,rax
  610331:	test   bl,bl
  610333:	jne    0x610341
  610335:	lea    rdi,[rip+0x1f54d6c]        # 0x25650a8
  61033c:	call   0x44b418
  610341:	mov    rax,r13
  610344:	movsxd rdx,r12d
  610347:	mov    rdi,rax
  61034a:	call   0x44b828
  61034f:	lea    rax,[rip+0x1f54d5a]        # 0x25650b0
  610356:	movzx  eax,BYTE PTR [rax]
  610359:	test   al,al
  61035b:	jne    0x6103c1
  61035d:	lea    rdi,[rip+0x1f54d4c]        # 0x25650b0
  610364:	call   0x44b2f8
  610369:	test   eax,eax
  61036b:	setne  al
  61036e:	test   al,al
  610370:	je     0x6103c1
  610372:	mov    ebx,0x0
  610377:	call   0xd28628
  61037c:	mov    esi,0x18
  610381:	mov    rdi,rax
  610384:	call   0xd28e44
  610389:	mov    DWORD PTR [rip+0x1f54d4d],eax        # 0x25650dc
  61038f:	lea    rdi,[rip+0x1f54d1a]        # 0x25650b0
  610396:	call   0x44b648
  61039b:	jmp    0x6103c1
  61039d:	mov    r12d,edx
  6103a0:	mov    r13,rax
  6103a3:	test   bl,bl
  6103a5:	jne    0x6103b3
  6103a7:	lea    rdi,[rip+0x1f54d02]        # 0x25650b0
  6103ae:	call   0x44b418
  6103b3:	mov    rax,r13
  6103b6:	movsxd rdx,r12d
  6103b9:	mov    rdi,rax
  6103bc:	call   0x44b828
  6103c1:	lea    rax,[rip+0x1f54cf0]        # 0x25650b8
  6103c8:	movzx  eax,BYTE PTR [rax]
  6103cb:	test   al,al
  6103cd:	jne    0x610433
  6103cf:	lea    rdi,[rip+0x1f54ce2]        # 0x25650b8
  6103d6:	call   0x44b2f8
  6103db:	test   eax,eax
  6103dd:	setne  al
  6103e0:	test   al,al
  6103e2:	je     0x610433
  6103e4:	mov    ebx,0x0
  6103e9:	call   0xd28628
  6103ee:	mov    esi,0x19
  6103f3:	mov    rdi,rax
  6103f6:	call   0xd28e44
  6103fb:	mov    DWORD PTR [rip+0x1f54cdf],eax        # 0x25650e0
  610401:	lea    rdi,[rip+0x1f54cb0]        # 0x25650b8
  610408:	call   0x44b648
  61040d:	jmp    0x610433
  61040f:	mov    r12d,edx
  610412:	mov    r13,rax
  610415:	test   bl,bl
  610417:	jne    0x610425
  610419:	lea    rdi,[rip+0x1f54c98]        # 0x25650b8
  610420:	call   0x44b418
  610425:	mov    rax,r13
  610428:	movsxd rdx,r12d
  61042b:	mov    rdi,rax
  61042e:	call   0x44b828
  610433:	lea    rax,[rip+0x1f54c86]        # 0x25650c0
  61043a:	movzx  eax,BYTE PTR [rax]
  61043d:	test   al,al
  61043f:	jne    0x6104a5
  610441:	lea    rdi,[rip+0x1f54c78]        # 0x25650c0
  610448:	call   0x44b2f8
  61044d:	test   eax,eax
  61044f:	setne  al
  610452:	test   al,al
  610454:	je     0x6104a5
  610456:	mov    ebx,0x0
  61045b:	call   0xd28628
  610460:	mov    esi,0x1a
  610465:	mov    rdi,rax
  610468:	call   0xd28e44
  61046d:	mov    DWORD PTR [rip+0x1f54c71],eax        # 0x25650e4
  610473:	lea    rdi,[rip+0x1f54c46]        # 0x25650c0
  61047a:	call   0x44b648
  61047f:	jmp    0x6104a5
  610481:	mov    r12d,edx
  610484:	mov    r13,rax
  610487:	test   bl,bl
  610489:	jne    0x610497
  61048b:	lea    rdi,[rip+0x1f54c2e]        # 0x25650c0
  610492:	call   0x44b418
  610497:	mov    rax,r13
  61049a:	movsxd rdx,r12d
  61049d:	mov    rdi,rax
  6104a0:	call   0x44b828
  6104a5:	lea    rax,[rip+0x1f54c1c]        # 0x25650c8
  6104ac:	movzx  eax,BYTE PTR [rax]
  6104af:	test   al,al
  6104b1:	jne    0x610517
  6104b3:	lea    rdi,[rip+0x1f54c0e]        # 0x25650c8
  6104ba:	call   0x44b2f8
  6104bf:	test   eax,eax
  6104c1:	setne  al
  6104c4:	test   al,al
  6104c6:	je     0x610517
  6104c8:	mov    ebx,0x0
  6104cd:	call   0xd28628
  6104d2:	mov    esi,0x1b
  6104d7:	mov    rdi,rax
  6104da:	call   0xd28e44
  6104df:	mov    DWORD PTR [rip+0x1f54c03],eax        # 0x25650e8
  6104e5:	lea    rdi,[rip+0x1f54bdc]        # 0x25650c8
  6104ec:	call   0x44b648
  6104f1:	jmp    0x610517
  6104f3:	mov    r12d,edx
  6104f6:	mov    r13,rax
  6104f9:	test   bl,bl
  6104fb:	jne    0x610509
  6104fd:	lea    rdi,[rip+0x1f54bc4]        # 0x25650c8
  610504:	call   0x44b418
  610509:	mov    rax,r13
  61050c:	movsxd rdx,r12d
  61050f:	mov    rdi,rax
  610512:	call   0x44b828
  610517:	mov    DWORD PTR [rbp-0x34],0x0
  61051e:	mov    rax,QWORD PTR [rbp-0x48]
  610522:	mov    rax,QWORD PTR [rax+0xa90]
  610529:	mov    rdi,rax
  61052c:	call   0x5ffb94
  610531:	mov    QWORD PTR [rbp-0x30],rax
  610535:	cmp    QWORD PTR [rbp-0x30],0x0
  61053a:	je     0x61073f
  610540:	mov    eax,0x0
  610545:	mov    DWORD PTR [rbp-0x24],eax
  610548:	mov    rax,QWORD PTR [rbp-0x30]
  61054c:	add    rax,0x268
  610552:	mov    rdi,rax
  610555:	call   0xadd282
  61055a:	mov    edx,DWORD PTR [rip+0x1f54b70]        # 0x25650d0
  610560:	imul   eax,edx
  610563:	cvtsi2sd xmm0,eax
  610567:	movsd  xmm1,QWORD PTR [rip+0xd8dce1]        # 0x139e250
  61056f:	divsd  xmm0,xmm1
  610573:	unpcklpd xmm0,xmm0
  610577:	cvtpd2ps xmm0,xmm0
  61057b:	movss  xmm1,DWORD PTR [rbp-0x24]
  610580:	addss  xmm0,xmm1
  610584:	movss  DWORD PTR [rbp-0x24],xmm0
  610589:	mov    rax,QWORD PTR [rbp-0x48]
  61058d:	mov    rax,QWORD PTR [rax+0xa90]
  610594:	movzx  eax,WORD PTR [rax+0xd6]
  61059b:	cwde
  61059c:	lea    edx,[rax+0x1]
  61059f:	mov    eax,DWORD PTR [rip+0x1f54b2f]        # 0x25650d4
  6105a5:	imul   eax,edx
  6105a8:	cvtsi2sd xmm0,eax
  6105ac:	movsd  xmm1,QWORD PTR [rip+0xd8dc9c]        # 0x139e250
  6105b4:	divsd  xmm0,xmm1
  6105b8:	unpcklpd xmm0,xmm0
  6105bc:	cvtpd2ps xmm0,xmm0
  6105c0:	movss  xmm1,DWORD PTR [rbp-0x24]
  6105c5:	addss  xmm0,xmm1
  6105c9:	movss  DWORD PTR [rbp-0x24],xmm0
  6105ce:	mov    rax,QWORD PTR [rbp-0x48]
  6105d2:	mov    esi,0x12
  6105d7:	mov    rdi,rax
  6105da:	call   0x4d483a
  6105df:	mov    edx,DWORD PTR [rip+0x1f54af3]        # 0x25650d8
  6105e5:	imul   eax,edx
  6105e8:	cvtsi2sd xmm0,eax
  6105ec:	movsd  xmm1,QWORD PTR [rip+0xd8dc5c]        # 0x139e250
  6105f4:	divsd  xmm0,xmm1
  6105f8:	unpcklpd xmm0,xmm0
  6105fc:	cvtpd2ps xmm0,xmm0
  610600:	movss  xmm1,DWORD PTR [rbp-0x24]
  610605:	addss  xmm0,xmm1
  610609:	movss  DWORD PTR [rbp-0x24],xmm0
  61060e:	mov    rax,QWORD PTR [rbp-0x48]
  610612:	mov    esi,0x13
  610617:	mov    rdi,rax
  61061a:	call   0x4d483a
  61061f:	mov    edx,DWORD PTR [rip+0x1f54ab7]        # 0x25650dc
  610625:	imul   eax,edx
  610628:	cvtsi2sd xmm0,eax
  61062c:	movsd  xmm1,QWORD PTR [rip+0xd8dc1c]        # 0x139e250
  610634:	divsd  xmm0,xmm1
  610638:	unpcklpd xmm0,xmm0
  61063c:	cvtpd2ps xmm0,xmm0
  610640:	movss  xmm1,DWORD PTR [rbp-0x24]
  610645:	addss  xmm0,xmm1
  610649:	movss  DWORD PTR [rbp-0x24],xmm0
  61064e:	mov    rax,QWORD PTR [rbp-0x48]
  610652:	mov    esi,0x14
  610657:	mov    rdi,rax
  61065a:	call   0x4d483a
  61065f:	mov    edx,DWORD PTR [rip+0x1f54a7b]        # 0x25650e0
  610665:	imul   eax,edx
  610668:	cvtsi2sd xmm0,eax
  61066c:	movsd  xmm1,QWORD PTR [rip+0xd8dbdc]        # 0x139e250
  610674:	divsd  xmm0,xmm1
  610678:	unpcklpd xmm0,xmm0
  61067c:	cvtpd2ps xmm0,xmm0
  610680:	movss  xmm1,DWORD PTR [rbp-0x24]
  610685:	addss  xmm0,xmm1
  610689:	movss  DWORD PTR [rbp-0x24],xmm0
  61068e:	mov    rax,QWORD PTR [rbp-0x48]
  610692:	mov    esi,0x15
  610697:	mov    rdi,rax
  61069a:	call   0x4d483a
  61069f:	mov    edx,DWORD PTR [rip+0x1f54a3f]        # 0x25650e4
  6106a5:	imul   eax,edx
  6106a8:	cvtsi2sd xmm0,eax
  6106ac:	movsd  xmm1,QWORD PTR [rip+0xd8db9c]        # 0x139e250
  6106b4:	divsd  xmm0,xmm1
  6106b8:	unpcklpd xmm0,xmm0
  6106bc:	cvtpd2ps xmm0,xmm0
  6106c0:	movss  xmm1,DWORD PTR [rbp-0x24]
  6106c5:	addss  xmm0,xmm1
  6106c9:	movss  DWORD PTR [rbp-0x24],xmm0
  6106ce:	mov    rax,QWORD PTR [rbp-0x48]
  6106d2:	mov    esi,0x16
  6106d7:	mov    rdi,rax
  6106da:	call   0x4d483a
  6106df:	mov    edx,DWORD PTR [rip+0x1f54a03]        # 0x25650e8
  6106e5:	imul   eax,edx
  6106e8:	cvtsi2sd xmm0,eax
  6106ec:	movsd  xmm1,QWORD PTR [rip+0xd8db5c]        # 0x139e250
  6106f4:	divsd  xmm0,xmm1
  6106f8:	unpcklpd xmm0,xmm0
  6106fc:	cvtpd2ps xmm0,xmm0
  610700:	movss  xmm1,DWORD PTR [rbp-0x24]
  610705:	addss  xmm0,xmm1
  610709:	movss  DWORD PTR [rbp-0x24],xmm0
  61070e:	mov    rax,QWORD PTR [rbp-0x48]
  610712:	mov    esi,0x1d2
  610717:	mov    rdi,rax
  61071a:	call   0x4d483a
  61071f:	cvtsi2ss xmm0,eax
  610723:	movss  xmm1,DWORD PTR [rbp-0x24]
  610728:	addss  xmm0,xmm1
  61072c:	movss  DWORD PTR [rbp-0x24],xmm0
  610731:	movss  xmm0,DWORD PTR [rbp-0x24]
  610736:	cvttss2si eax,xmm0
  61073a:	mov    DWORD PTR [rbp-0x34],eax
  61073d:	jmp    0x610767
  61073f:	mov    rax,QWORD PTR [rbp-0x48]
  610743:	mov    esi,0x1d2
  610748:	mov    rdi,rax
  61074b:	call   0x4d483a
  610750:	add    DWORD PTR [rbp-0x34],eax
  610753:	mov    rax,QWORD PTR [rbp-0x48]
  610757:	mov    esi,0x2a
  61075c:	mov    rdi,rax
  61075f:	call   0x4d483a
  610764:	add    DWORD PTR [rbp-0x34],eax
  610767:	mov    edx,DWORD PTR [rbp-0x34]
  61076a:	mov    rax,QWORD PTR [rbp-0x48]
  61076e:	mov    ecx,0x0
  610773:	mov    esi,0x1d9
  610778:	mov    rdi,rax
  61077b:	call   0x60abe0
  610780:	add    rsp,0x38
  610784:	pop    rbx
  610785:	pop    r12
  610787:	pop    r13
  610789:	leave
  61078a:	ret


# ARCHIVE ENTRY: evidence/function-6a59b6.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000006a59b6 <.data+0x2a59b6>:
  6a59b6:	push   rbp
  6a59b7:	mov    rbp,rsp
  6a59ba:	push   rbx
  6a59bb:	sub    rsp,0x28
  6a59bf:	mov    QWORD PTR [rbp-0x18],rdi
  6a59c3:	mov    QWORD PTR [rbp-0x20],rsi
  6a59c7:	mov    DWORD PTR [rbp-0x24],edx
  6a59ca:	mov    DWORD PTR [rbp-0x28],ecx
  6a59cd:	cmp    QWORD PTR [rbp-0x20],0x0
  6a59d2:	je     0x6a59da
  6a59d4:	cmp    DWORD PTR [rbp-0x24],0x0
  6a59d8:	jns    0x6a59e4
  6a59da:	mov    eax,0x0
  6a59df:	jmp    0x6a61f9
  6a59e4:	mov    rax,QWORD PTR [rbp-0x20]
  6a59e8:	mov    rax,QWORD PTR [rax]
  6a59eb:	add    rax,0x48
  6a59ef:	mov    rax,QWORD PTR [rax]
  6a59f2:	mov    rdx,QWORD PTR [rbp-0x18]
  6a59f6:	add    rdx,0x8
  6a59fa:	mov    esi,DWORD PTR [rbp-0x24]
  6a59fd:	mov    rbx,QWORD PTR [rbp-0x20]
  6a5a01:	mov    r9d,0x1
  6a5a07:	mov    r8,rdx
  6a5a0a:	mov    ecx,0x0
  6a5a0f:	lea    rdx,[rip+0xd0e742]        # 0x13b4158
  6a5a16:	mov    rdi,rbx
  6a5a19:	call   rax
  6a5a1b:	mov    rax,QWORD PTR [rbp-0x20]
  6a5a1f:	mov    rax,QWORD PTR [rax]
  6a5a22:	add    rax,0x48
  6a5a26:	mov    rax,QWORD PTR [rax]
  6a5a29:	mov    rdx,QWORD PTR [rbp-0x18]
  6a5a2d:	add    rdx,0xc
  6a5a31:	mov    esi,DWORD PTR [rbp-0x24]
  6a5a34:	mov    rbx,QWORD PTR [rbp-0x20]
  6a5a38:	mov    r9d,0x1
  6a5a3e:	mov    r8,rdx
  6a5a41:	mov    ecx,0x0
  6a5a46:	lea    rdx,[rip+0xd0e70e]        # 0x13b415b
  6a5a4d:	mov    rdi,rbx
  6a5a50:	call   rax
  6a5a52:	mov    rax,QWORD PTR [rbp-0x20]
  6a5a56:	mov    rax,QWORD PTR [rax]
  6a5a59:	add    rax,0x48
  6a5a5d:	mov    rax,QWORD PTR [rax]
  6a5a60:	mov    rdx,QWORD PTR [rbp-0x18]
  6a5a64:	add    rdx,0x10
  6a5a68:	mov    esi,DWORD PTR [rbp-0x24]
  6a5a6b:	mov    rbx,QWORD PTR [rbp-0x20]
  6a5a6f:	mov    r9d,0x1
  6a5a75:	mov    r8,rdx
  6a5a78:	mov    ecx,0x0
  6a5a7d:	lea    rdx,[rip+0xd0e6df]        # 0x13b4163
  6a5a84:	mov    rdi,rbx
  6a5a87:	call   rax
  6a5a89:	mov    rax,QWORD PTR [rbp-0x20]
  6a5a8d:	mov    rax,QWORD PTR [rax]
  6a5a90:	add    rax,0x48
  6a5a94:	mov    rax,QWORD PTR [rax]
  6a5a97:	mov    rdx,QWORD PTR [rbp-0x18]
  6a5a9b:	add    rdx,0x14
  6a5a9f:	mov    esi,DWORD PTR [rbp-0x24]
  6a5aa2:	mov    rbx,QWORD PTR [rbp-0x20]
  6a5aa6:	mov    r9d,0x1
  6a5aac:	mov    r8,rdx
  6a5aaf:	mov    ecx,0x0
  6a5ab4:	lea    rdx,[rip+0xd0e6ae]        # 0x13b4169
  6a5abb:	mov    rdi,rbx
  6a5abe:	call   rax
  6a5ac0:	mov    rax,QWORD PTR [rbp-0x20]
  6a5ac4:	mov    rax,QWORD PTR [rax]
  6a5ac7:	add    rax,0x48
  6a5acb:	mov    rax,QWORD PTR [rax]
  6a5ace:	mov    rdx,QWORD PTR [rbp-0x18]
  6a5ad2:	add    rdx,0x18
  6a5ad6:	mov    esi,DWORD PTR [rbp-0x24]
  6a5ad9:	mov    rbx,QWORD PTR [rbp-0x20]
  6a5add:	mov    r9d,0x1
  6a5ae3:	mov    r8,rdx
  6a5ae6:	mov    ecx,0x0
  6a5aeb:	lea    rdx,[rip+0xd0e67e]        # 0x13b4170
  6a5af2:	mov    rdi,rbx
  6a5af5:	call   rax
  6a5af7:	mov    rax,QWORD PTR [rbp-0x18]
  6a5afb:	mov    eax,DWORD PTR [rax+0x18]
  6a5afe:	cmp    eax,0xffffffff
  6a5b01:	jne    0x6a5b0e
  6a5b03:	mov    rax,QWORD PTR [rbp-0x18]
  6a5b07:	mov    DWORD PTR [rax+0x18],0x0
  6a5b0e:	mov    rax,QWORD PTR [rbp-0x18]
  6a5b12:	mov    ecx,DWORD PTR [rax+0x18]
  6a5b15:	mov    edx,0x51eb851f
  6a5b1a:	mov    eax,ecx
  6a5b1c:	imul   edx
  6a5b1e:	sar    edx,0x5
  6a5b21:	mov    eax,ecx
  6a5b23:	sar    eax,0x1f
  6a5b26:	sub    edx,eax
  6a5b28:	mov    rax,QWORD PTR [rbp-0x18]
  6a5b2c:	mov    DWORD PTR [rax+0x1c],edx
  6a5b2f:	mov    rax,QWORD PTR [rbp-0x18]
  6a5b33:	mov    ecx,DWORD PTR [rax+0x18]
  6a5b36:	mov    edx,0x51eb851f
  6a5b3b:	mov    eax,ecx
  6a5b3d:	imul   edx
  6a5b3f:	sar    edx,0x5
  6a5b42:	mov    eax,ecx
  6a5b44:	sar    eax,0x1f
  6a5b47:	mov    ebx,edx
  6a5b49:	sub    ebx,eax
  6a5b4b:	mov    eax,ebx
  6a5b4d:	imul   eax,eax,0x64
  6a5b50:	mov    edx,ecx
  6a5b52:	sub    edx,eax
  6a5b54:	mov    eax,edx
  6a5b56:	mov    rdx,QWORD PTR [rbp-0x18]
  6a5b5a:	mov    DWORD PTR [rdx+0x18],eax
  6a5b5d:	mov    rax,QWORD PTR [rbp-0x20]
  6a5b61:	mov    rax,QWORD PTR [rax]
  6a5b64:	add    rax,0x48
  6a5b68:	mov    rax,QWORD PTR [rax]
  6a5b6b:	mov    rdx,QWORD PTR [rbp-0x18]
  6a5b6f:	add    rdx,0x20
  6a5b73:	mov    esi,DWORD PTR [rbp-0x24]
  6a5b76:	mov    rbx,QWORD PTR [rbp-0x20]
  6a5b7a:	mov    r9d,0x1
  6a5b80:	mov    r8,rdx
  6a5b83:	mov    ecx,0x0
  6a5b88:	lea    rdx,[rip+0xd0e5e6]        # 0x13b4175
  6a5b8f:	mov    rdi,rbx
  6a5b92:	call   rax
  6a5b94:	mov    rax,QWORD PTR [rbp-0x20]
  6a5b98:	mov    rax,QWORD PTR [rax]
  6a5b9b:	add    rax,0x48
  6a5b9f:	mov    rax,QWORD PTR [rax]
  6a5ba2:	mov    rdx,QWORD PTR [rbp-0x18]
  6a5ba6:	add    rdx,0x24
  6a5baa:	mov    esi,DWORD PTR [rbp-0x24]
  6a5bad:	mov    rbx,QWORD PTR [rbp-0x20]
  6a5bb1:	mov    r9d,0x1
  6a5bb7:	mov    r8,rdx
  6a5bba:	mov    ecx,0x0
  6a5bbf:	lea    rdx,[rip+0xd0e5b6]        # 0x13b417c
  6a5bc6:	mov    rdi,rbx
  6a5bc9:	call   rax
  6a5bcb:	mov    rax,QWORD PTR [rbp-0x20]
  6a5bcf:	mov    rax,QWORD PTR [rax]
  6a5bd2:	add    rax,0x48
  6a5bd6:	mov    rax,QWORD PTR [rax]
  6a5bd9:	mov    rdx,QWORD PTR [rbp-0x18]
  6a5bdd:	add    rdx,0x28
  6a5be1:	mov    esi,DWORD PTR [rbp-0x24]
  6a5be4:	mov    rbx,QWORD PTR [rbp-0x20]
  6a5be8:	mov    r9d,0x1
  6a5bee:	mov    r8,rdx
  6a5bf1:	mov    ecx,0x0
  6a5bf6:	lea    rdx,[rip+0xd0e586]        # 0x13b4183
  6a5bfd:	mov    rdi,rbx
  6a5c00:	call   rax
  6a5c02:	mov    rax,QWORD PTR [rbp-0x20]
  6a5c06:	mov    rax,QWORD PTR [rax]
  6a5c09:	add    rax,0x48
  6a5c0d:	mov    rax,QWORD PTR [rax]
  6a5c10:	mov    rdx,QWORD PTR [rbp-0x18]
  6a5c14:	add    rdx,0x2c
  6a5c18:	mov    esi,DWORD PTR [rbp-0x24]
  6a5c1b:	mov    rbx,QWORD PTR [rbp-0x20]
  6a5c1f:	mov    r9d,0x1
  6a5c25:	mov    r8,rdx
  6a5c28:	mov    ecx,0x0
  6a5c2d:	lea    rdx,[rip+0xd0e55a]        # 0x13b418e
  6a5c34:	mov    rdi,rbx
  6a5c37:	call   rax
  6a5c39:	mov    rax,QWORD PTR [rbp-0x20]
  6a5c3d:	mov    rax,QWORD PTR [rax]
  6a5c40:	add    rax,0x48
  6a5c44:	mov    rax,QWORD PTR [rax]
  6a5c47:	mov    rdx,QWORD PTR [rbp-0x18]
  6a5c4b:	add    rdx,0x30
  6a5c4f:	mov    esi,DWORD PTR [rbp-0x24]
  6a5c52:	mov    rbx,QWORD PTR [rbp-0x20]
  6a5c56:	mov    r9d,0x1
  6a5c5c:	mov    r8,rdx
  6a5c5f:	mov    ecx,0x0
  6a5c64:	lea    rdx,[rip+0xd0e52c]        # 0x13b4197
  6a5c6b:	mov    rdi,rbx
  6a5c6e:	call   rax
  6a5c70:	mov    rax,QWORD PTR [rbp-0x20]
  6a5c74:	mov    rax,QWORD PTR [rax]
  6a5c77:	add    rax,0x48
  6a5c7b:	mov    rax,QWORD PTR [rax]
  6a5c7e:	mov    rdx,QWORD PTR [rbp-0x18]
  6a5c82:	add    rdx,0x34
  6a5c86:	mov    esi,DWORD PTR [rbp-0x24]
  6a5c89:	mov    rbx,QWORD PTR [rbp-0x20]
  6a5c8d:	mov    r9d,0x1
  6a5c93:	mov    r8,rdx
  6a5c96:	mov    ecx,0xffffffff
  6a5c9b:	lea    rdx,[rip+0xd0e500]        # 0x13b41a2
  6a5ca2:	mov    rdi,rbx
  6a5ca5:	call   rax
  6a5ca7:	mov    rax,QWORD PTR [rbp-0x20]
  6a5cab:	mov    rax,QWORD PTR [rax]
  6a5cae:	add    rax,0x48
  6a5cb2:	mov    rax,QWORD PTR [rax]
  6a5cb5:	mov    rdx,QWORD PTR [rbp-0x18]
  6a5cb9:	add    rdx,0x38
  6a5cbd:	mov    esi,DWORD PTR [rbp-0x24]
  6a5cc0:	mov    rbx,QWORD PTR [rbp-0x20]
  6a5cc4:	mov    r9d,0x1
  6a5cca:	mov    r8,rdx
  6a5ccd:	mov    ecx,0x0
  6a5cd2:	lea    rdx,[rip+0xd0e4d5]        # 0x13b41ae
  6a5cd9:	mov    rdi,rbx
  6a5cdc:	call   rax
  6a5cde:	mov    rax,QWORD PTR [rbp-0x20]
  6a5ce2:	mov    rax,QWORD PTR [rax]
  6a5ce5:	add    rax,0x48
  6a5ce9:	mov    rax,QWORD PTR [rax]
  6a5cec:	mov    rdx,QWORD PTR [rbp-0x18]
  6a5cf0:	add    rdx,0x40
  6a5cf4:	mov    esi,DWORD PTR [rbp-0x24]
  6a5cf7:	mov    rbx,QWORD PTR [rbp-0x20]
  6a5cfb:	mov    r9d,0x1
  6a5d01:	mov    r8,rdx
  6a5d04:	mov    ecx,0x1
  6a5d09:	lea    rdx,[rip+0xd0e4a9]        # 0x13b41b9
  6a5d10:	mov    rdi,rbx
  6a5d13:	call   rax
  6a5d15:	mov    rax,QWORD PTR [rbp-0x20]
  6a5d19:	mov    rax,QWORD PTR [rax]
  6a5d1c:	add    rax,0x48
  6a5d20:	mov    rax,QWORD PTR [rax]
  6a5d23:	mov    rdx,QWORD PTR [rbp-0x18]
  6a5d27:	add    rdx,0x44
  6a5d2b:	mov    esi,DWORD PTR [rbp-0x24]
  6a5d2e:	mov    rbx,QWORD PTR [rbp-0x20]
  6a5d32:	mov    r9d,0x1
  6a5d38:	mov    r8,rdx
  6a5d3b:	mov    ecx,0x0
  6a5d40:	lea    rdx,[rip+0xd0e478]        # 0x13b41bf
  6a5d47:	mov    rdi,rbx
  6a5d4a:	call   rax
  6a5d4c:	mov    rax,QWORD PTR [rbp-0x20]
  6a5d50:	mov    rax,QWORD PTR [rax]
  6a5d53:	add    rax,0x48
  6a5d57:	mov    rax,QWORD PTR [rax]
  6a5d5a:	mov    rdx,QWORD PTR [rbp-0x18]
  6a5d5e:	add    rdx,0x4c
  6a5d62:	mov    esi,DWORD PTR [rbp-0x24]
  6a5d65:	mov    rbx,QWORD PTR [rbp-0x20]
  6a5d69:	mov    r9d,0x1
  6a5d6f:	mov    r8,rdx
  6a5d72:	mov    ecx,0x0
  6a5d77:	lea    rdx,[rip+0xd0e44b]        # 0x13b41c9
  6a5d7e:	mov    rdi,rbx
  6a5d81:	call   rax
  6a5d83:	mov    rax,QWORD PTR [rbp-0x20]
  6a5d87:	mov    rax,QWORD PTR [rax]
  6a5d8a:	add    rax,0x48
  6a5d8e:	mov    rax,QWORD PTR [rax]
  6a5d91:	mov    rdx,QWORD PTR [rbp-0x18]
  6a5d95:	add    rdx,0x50
  6a5d99:	mov    esi,DWORD PTR [rbp-0x24]
  6a5d9c:	mov    rbx,QWORD PTR [rbp-0x20]
  6a5da0:	mov    r9d,0x1
  6a5da6:	mov    r8,rdx
  6a5da9:	mov    ecx,0x0
  6a5dae:	lea    rdx,[rip+0xd0e422]        # 0x13b41d7
  6a5db5:	mov    rdi,rbx
  6a5db8:	call   rax
  6a5dba:	mov    rax,QWORD PTR [rbp-0x20]
  6a5dbe:	mov    rax,QWORD PTR [rax]
  6a5dc1:	add    rax,0x48
  6a5dc5:	mov    rax,QWORD PTR [rax]
  6a5dc8:	mov    rdx,QWORD PTR [rbp-0x18]
  6a5dcc:	add    rdx,0x54
  6a5dd0:	mov    esi,DWORD PTR [rbp-0x24]
  6a5dd3:	mov    rbx,QWORD PTR [rbp-0x20]
  6a5dd7:	mov    r9d,0x1
  6a5ddd:	mov    r8,rdx
  6a5de0:	mov    ecx,0x0
  6a5de5:	lea    rdx,[rip+0xd0e3f7]        # 0x13b41e3
  6a5dec:	mov    rdi,rbx
  6a5def:	call   rax
  6a5df1:	mov    rax,QWORD PTR [rbp-0x20]
  6a5df5:	mov    rax,QWORD PTR [rax]
  6a5df8:	add    rax,0x48
  6a5dfc:	mov    rax,QWORD PTR [rax]
  6a5dff:	mov    rdx,QWORD PTR [rbp-0x18]
  6a5e03:	add    rdx,0x58
  6a5e07:	mov    esi,DWORD PTR [rbp-0x24]
  6a5e0a:	mov    rbx,QWORD PTR [rbp-0x20]
  6a5e0e:	mov    r9d,0x1
  6a5e14:	mov    r8,rdx
  6a5e17:	mov    ecx,0x0
  6a5e1c:	lea    rdx,[rip+0xd0e3d1]        # 0x13b41f4
  6a5e23:	mov    rdi,rbx
  6a5e26:	call   rax
  6a5e28:	mov    rax,QWORD PTR [rbp-0x20]
  6a5e2c:	mov    rax,QWORD PTR [rax]
  6a5e2f:	add    rax,0x48
  6a5e33:	mov    rax,QWORD PTR [rax]
  6a5e36:	mov    rdx,QWORD PTR [rbp-0x18]
  6a5e3a:	add    rdx,0x5c
  6a5e3e:	mov    esi,DWORD PTR [rbp-0x24]
  6a5e41:	mov    rbx,QWORD PTR [rbp-0x20]
  6a5e45:	mov    r9d,0x1
  6a5e4b:	mov    r8,rdx
  6a5e4e:	mov    ecx,0x0
  6a5e53:	lea    rdx,[rip+0xd0e3b2]        # 0x13b420c
  6a5e5a:	mov    rdi,rbx
  6a5e5d:	call   rax
  6a5e5f:	mov    rax,QWORD PTR [rbp-0x20]
  6a5e63:	mov    rax,QWORD PTR [rax]
  6a5e66:	add    rax,0x48
  6a5e6a:	mov    rax,QWORD PTR [rax]
  6a5e6d:	mov    rdx,QWORD PTR [rbp-0x18]
  6a5e71:	add    rdx,0x60
  6a5e75:	mov    esi,DWORD PTR [rbp-0x24]
  6a5e78:	mov    rbx,QWORD PTR [rbp-0x20]
  6a5e7c:	mov    r9d,0x1
  6a5e82:	mov    r8,rdx
  6a5e85:	mov    ecx,0x0
  6a5e8a:	lea    rdx,[rip+0xd0e394]        # 0x13b4225
  6a5e91:	mov    rdi,rbx
  6a5e94:	call   rax
  6a5e96:	mov    rax,QWORD PTR [rbp-0x20]
  6a5e9a:	mov    rax,QWORD PTR [rax]
  6a5e9d:	add    rax,0x48
  6a5ea1:	mov    rax,QWORD PTR [rax]
  6a5ea4:	mov    rdx,QWORD PTR [rbp-0x18]
  6a5ea8:	add    rdx,0x64
  6a5eac:	mov    esi,DWORD PTR [rbp-0x24]
  6a5eaf:	mov    rbx,QWORD PTR [rbp-0x20]
  6a5eb3:	mov    r9d,0x1
  6a5eb9:	mov    r8,rdx
  6a5ebc:	mov    ecx,0x0
  6a5ec1:	lea    rdx,[rip+0xd0e369]        # 0x13b4231
  6a5ec8:	mov    rdi,rbx
  6a5ecb:	call   rax
  6a5ecd:	mov    rax,QWORD PTR [rbp-0x20]
  6a5ed1:	mov    rax,QWORD PTR [rax]
  6a5ed4:	add    rax,0x48
  6a5ed8:	mov    rax,QWORD PTR [rax]
  6a5edb:	mov    rdx,QWORD PTR [rbp-0x18]
  6a5edf:	add    rdx,0x68
  6a5ee3:	mov    esi,DWORD PTR [rbp-0x24]
  6a5ee6:	mov    rbx,QWORD PTR [rbp-0x20]
  6a5eea:	mov    r9d,0x1
  6a5ef0:	mov    r8,rdx
  6a5ef3:	mov    ecx,0x0
  6a5ef8:	lea    rdx,[rip+0xd0e33e]        # 0x13b423d
  6a5eff:	mov    rdi,rbx
  6a5f02:	call   rax
  6a5f04:	mov    rax,QWORD PTR [rbp-0x20]
  6a5f08:	mov    rax,QWORD PTR [rax]
  6a5f0b:	add    rax,0x48
  6a5f0f:	mov    rax,QWORD PTR [rax]
  6a5f12:	mov    rdx,QWORD PTR [rbp-0x18]
  6a5f16:	add    rdx,0x6c
  6a5f1a:	mov    esi,DWORD PTR [rbp-0x24]
  6a5f1d:	mov    rbx,QWORD PTR [rbp-0x20]
  6a5f21:	mov    r9d,0x1
  6a5f27:	mov    r8,rdx
  6a5f2a:	mov    ecx,0x0
  6a5f2f:	lea    rdx,[rip+0xd0e312]        # 0x13b4248
  6a5f36:	mov    rdi,rbx
  6a5f39:	call   rax
  6a5f3b:	mov    rax,QWORD PTR [rbp-0x20]
  6a5f3f:	mov    rax,QWORD PTR [rax]
  6a5f42:	add    rax,0x48
  6a5f46:	mov    rax,QWORD PTR [rax]
  6a5f49:	mov    rdx,QWORD PTR [rbp-0x18]
  6a5f4d:	add    rdx,0x70
  6a5f51:	mov    esi,DWORD PTR [rbp-0x24]
  6a5f54:	mov    rbx,QWORD PTR [rbp-0x20]
  6a5f58:	mov    r9d,0x1
  6a5f5e:	mov    r8,rdx
  6a5f61:	mov    ecx,0x0
  6a5f66:	lea    rdx,[rip+0xd0e2e8]        # 0x13b4255
  6a5f6d:	mov    rdi,rbx
  6a5f70:	call   rax
  6a5f72:	mov    rax,QWORD PTR [rbp-0x20]
  6a5f76:	mov    rax,QWORD PTR [rax]
  6a5f79:	add    rax,0x48
  6a5f7d:	mov    rax,QWORD PTR [rax]
  6a5f80:	mov    rdx,QWORD PTR [rbp-0x18]
  6a5f84:	add    rdx,0x74
  6a5f88:	mov    esi,DWORD PTR [rbp-0x24]
  6a5f8b:	mov    rbx,QWORD PTR [rbp-0x20]
  6a5f8f:	mov    r9d,0x1
  6a5f95:	mov    r8,rdx
  6a5f98:	mov    ecx,0x0
  6a5f9d:	lea    rdx,[rip+0xd0e2bd]        # 0x13b4261
  6a5fa4:	mov    rdi,rbx
  6a5fa7:	call   rax
  6a5fa9:	mov    rax,QWORD PTR [rbp-0x20]
  6a5fad:	mov    rax,QWORD PTR [rax]
  6a5fb0:	add    rax,0x48
  6a5fb4:	mov    rax,QWORD PTR [rax]
  6a5fb7:	mov    rdx,QWORD PTR [rbp-0x18]
  6a5fbb:	add    rdx,0x78
  6a5fbf:	mov    esi,DWORD PTR [rbp-0x24]
  6a5fc2:	mov    rbx,QWORD PTR [rbp-0x20]
  6a5fc6:	mov    r9d,0x1
  6a5fcc:	mov    r8,rdx
  6a5fcf:	mov    ecx,0x0
  6a5fd4:	lea    rdx,[rip+0xd0e28f]        # 0x13b426a
  6a5fdb:	mov    rdi,rbx
  6a5fde:	call   rax
  6a5fe0:	mov    rax,QWORD PTR [rbp-0x20]
  6a5fe4:	mov    rax,QWORD PTR [rax]
  6a5fe7:	add    rax,0x48
  6a5feb:	mov    rax,QWORD PTR [rax]
  6a5fee:	mov    rdx,QWORD PTR [rbp-0x18]
  6a5ff2:	add    rdx,0x7c
  6a5ff6:	mov    esi,DWORD PTR [rbp-0x24]
  6a5ff9:	mov    rbx,QWORD PTR [rbp-0x20]
  6a5ffd:	mov    r9d,0x1
  6a6003:	mov    r8,rdx
  6a6006:	mov    ecx,0x0
  6a600b:	lea    rdx,[rip+0xd0e264]        # 0x13b4276
  6a6012:	mov    rdi,rbx
  6a6015:	call   rax
  6a6017:	mov    rax,QWORD PTR [rbp-0x20]
  6a601b:	mov    rax,QWORD PTR [rax]
  6a601e:	add    rax,0x48
  6a6022:	mov    rax,QWORD PTR [rax]
  6a6025:	mov    rdx,QWORD PTR [rbp-0x18]
  6a6029:	sub    rdx,0xffffffffffffff80
  6a602d:	mov    esi,DWORD PTR [rbp-0x24]
  6a6030:	mov    rbx,QWORD PTR [rbp-0x20]
  6a6034:	mov    r9d,0x1
  6a603a:	mov    r8,rdx
  6a603d:	mov    ecx,0x0
  6a6042:	lea    rdx,[rip+0xd0e242]        # 0x13b428b
  6a6049:	mov    rdi,rbx
  6a604c:	call   rax
  6a604e:	mov    rax,QWORD PTR [rbp-0x20]
  6a6052:	mov    rax,QWORD PTR [rax]
  6a6055:	add    rax,0x48
  6a6059:	mov    rax,QWORD PTR [rax]
  6a605c:	mov    rdx,QWORD PTR [rbp-0x18]
  6a6060:	add    rdx,0x84
  6a6067:	mov    esi,DWORD PTR [rbp-0x24]
  6a606a:	mov    rbx,QWORD PTR [rbp-0x20]
  6a606e:	mov    r9d,0x1
  6a6074:	mov    r8,rdx
  6a6077:	mov    ecx,0x0
  6a607c:	lea    rdx,[rip+0xd0e21c]        # 0x13b429f
  6a6083:	mov    rdi,rbx
  6a6086:	call   rax
  6a6088:	mov    rax,QWORD PTR [rbp-0x20]
  6a608c:	mov    rax,QWORD PTR [rax]
  6a608f:	add    rax,0x48
  6a6093:	mov    rax,QWORD PTR [rax]
  6a6096:	mov    rdx,QWORD PTR [rbp-0x18]
  6a609a:	add    rdx,0x88
  6a60a1:	mov    esi,DWORD PTR [rbp-0x24]
  6a60a4:	mov    rbx,QWORD PTR [rbp-0x20]
  6a60a8:	mov    r9d,0x1
  6a60ae:	mov    r8,rdx
  6a60b1:	mov    ecx,0x0
  6a60b6:	lea    rdx,[rip+0xd0e1f3]        # 0x13b42b0
  6a60bd:	mov    rdi,rbx
  6a60c0:	call   rax
  6a60c2:	mov    rax,QWORD PTR [rbp-0x20]
  6a60c6:	mov    rax,QWORD PTR [rax]
  6a60c9:	add    rax,0x48
  6a60cd:	mov    rax,QWORD PTR [rax]
  6a60d0:	mov    rdx,QWORD PTR [rbp-0x18]
  6a60d4:	add    rdx,0x8c
  6a60db:	mov    esi,DWORD PTR [rbp-0x24]
  6a60de:	mov    rbx,QWORD PTR [rbp-0x20]
  6a60e2:	mov    r9d,0x1
  6a60e8:	mov    r8,rdx
  6a60eb:	mov    ecx,0x0
  6a60f0:	lea    rdx,[rip+0xd0e1cc]        # 0x13b42c3
  6a60f7:	mov    rdi,rbx
  6a60fa:	call   rax
  6a60fc:	mov    rax,QWORD PTR [rbp-0x20]
  6a6100:	mov    rax,QWORD PTR [rax]
  6a6103:	add    rax,0x48
  6a6107:	mov    rax,QWORD PTR [rax]
  6a610a:	mov    rdx,QWORD PTR [rbp-0x18]
  6a610e:	add    rdx,0x48
  6a6112:	mov    esi,DWORD PTR [rbp-0x24]
  6a6115:	mov    rbx,QWORD PTR [rbp-0x20]
  6a6119:	mov    r9d,0x1
  6a611f:	mov    r8,rdx
  6a6122:	mov    ecx,0x0
  6a6127:	lea    rdx,[rip+0xd0e1ab]        # 0x13b42d9
  6a612e:	mov    rdi,rbx
  6a6131:	call   rax
  6a6133:	mov    rax,QWORD PTR [rbp-0x20]
  6a6137:	mov    rax,QWORD PTR [rax]
  6a613a:	add    rax,0x48
  6a613e:	mov    rax,QWORD PTR [rax]
  6a6141:	mov    rdx,QWORD PTR [rbp-0x18]
  6a6145:	add    rdx,0x90
  6a614c:	mov    esi,DWORD PTR [rbp-0x24]
  6a614f:	mov    rbx,QWORD PTR [rbp-0x20]
  6a6153:	mov    r9d,0x1
  6a6159:	mov    r8,rdx
  6a615c:	mov    ecx,0x3e8
  6a6161:	lea    rdx,[rip+0xd0e17f]        # 0x13b42e7
  6a6168:	mov    rdi,rbx
  6a616b:	call   rax
  6a616d:	mov    rax,QWORD PTR [rbp-0x20]
  6a6171:	mov    rax,QWORD PTR [rax]
  6a6174:	add    rax,0x48
  6a6178:	mov    rax,QWORD PTR [rax]
  6a617b:	mov    rdx,QWORD PTR [rbp-0x18]
  6a617f:	add    rdx,0x94
  6a6186:	mov    esi,DWORD PTR [rbp-0x24]
  6a6189:	mov    rbx,QWORD PTR [rbp-0x20]
  6a618d:	mov    r9d,0x1
  6a6193:	mov    r8,rdx
  6a6196:	mov    ecx,0x0
  6a619b:	lea    rdx,[rip+0xd0e163]        # 0x13b4305
  6a61a2:	mov    rdi,rbx
  6a61a5:	call   rax
  6a61a7:	mov    rax,QWORD PTR [rbp-0x20]
  6a61ab:	mov    rax,QWORD PTR [rax]
  6a61ae:	add    rax,0x48
  6a61b2:	mov    rax,QWORD PTR [rax]
  6a61b5:	mov    rdx,QWORD PTR [rbp-0x18]
  6a61b9:	add    rdx,0x3c
  6a61bd:	mov    esi,DWORD PTR [rbp-0x24]
  6a61c0:	mov    rbx,QWORD PTR [rbp-0x20]
  6a61c4:	mov    r9d,0x1
  6a61ca:	mov    r8,rdx
  6a61cd:	mov    ecx,0x0
  6a61d2:	lea    rdx,[rip+0xd0e145]        # 0x13b431e
  6a61d9:	mov    rdi,rbx
  6a61dc:	call   rax
  6a61de:	mov    rax,QWORD PTR [rbp-0x18]
  6a61e2:	mov    eax,DWORD PTR [rax+0x3c]
  6a61e5:	mov    edx,eax
  6a61e7:	and    edx,0x3870
  6a61ed:	mov    rax,QWORD PTR [rbp-0x18]
  6a61f1:	mov    DWORD PTR [rax+0x3c],edx
  6a61f4:	mov    eax,0x1
  6a61f9:	add    rsp,0x28
  6a61fd:	pop    rbx
  6a61fe:	leave
  6a61ff:	ret


# ARCHIVE ENTRY: evidence/function-6a6200.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000006a6200 <.data+0x2a6200>:
  6a6200:	push   rbp
  6a6201:	mov    rbp,rsp
  6a6204:	push   r12
  6a6206:	push   rbx
  6a6207:	sub    rsp,0x3e0
  6a620e:	mov    QWORD PTR [rbp-0x3c8],rdi
  6a6215:	mov    QWORD PTR [rbp-0x3d0],rsi
  6a621c:	mov    DWORD PTR [rbp-0x3d4],edx
  6a6222:	mov    DWORD PTR [rbp-0x3d8],ecx
  6a6228:	cmp    DWORD PTR [rbp-0x3d8],0x1
  6a622f:	jle    0x6a7135
  6a6235:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a623c:	mov    rax,QWORD PTR [rax]
  6a623f:	add    rax,0x48
  6a6243:	mov    rbx,QWORD PTR [rax]
  6a6246:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a624c:	movsxd rdx,eax
  6a624f:	mov    rax,rdx
  6a6252:	shl    rax,0x2
  6a6256:	add    rax,rdx
  6a6259:	add    rax,rax
  6a625c:	add    rax,rdx
  6a625f:	shl    rax,0x5
  6a6263:	add    rax,0x94
  6a6269:	add    rax,QWORD PTR [rbp-0x3c8]
  6a6270:	lea    rdx,[rax+0x8]
  6a6274:	mov    esi,DWORD PTR [rbp-0x3d8]
  6a627a:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a6281:	mov    r9d,0x1
  6a6287:	mov    r8,rdx
  6a628a:	mov    ecx,0x0
  6a628f:	lea    rdx,[rip+0xd0e09a]        # 0x13b4330
  6a6296:	mov    rdi,rax
  6a6299:	call   rbx
  6a629b:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a62a2:	mov    rax,QWORD PTR [rax]
  6a62a5:	add    rax,0x48
  6a62a9:	mov    rbx,QWORD PTR [rax]
  6a62ac:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a62b2:	movsxd rdx,eax
  6a62b5:	mov    rax,rdx
  6a62b8:	shl    rax,0x2
  6a62bc:	add    rax,rdx
  6a62bf:	add    rax,rax
  6a62c2:	add    rax,rdx
  6a62c5:	shl    rax,0x5
  6a62c9:	add    rax,0x9c
  6a62cf:	add    rax,QWORD PTR [rbp-0x3c8]
  6a62d6:	lea    rdx,[rax+0x8]
  6a62da:	mov    esi,DWORD PTR [rbp-0x3d8]
  6a62e0:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a62e7:	mov    r9d,0x1
  6a62ed:	mov    r8,rdx
  6a62f0:	mov    ecx,0x0
  6a62f5:	lea    rdx,[rip+0xd0e040]        # 0x13b433c
  6a62fc:	mov    rdi,rax
  6a62ff:	call   rbx
  6a6301:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a6308:	mov    rax,QWORD PTR [rax]
  6a630b:	add    rax,0x48
  6a630f:	mov    rbx,QWORD PTR [rax]
  6a6312:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a6318:	movsxd rdx,eax
  6a631b:	mov    rax,rdx
  6a631e:	shl    rax,0x2
  6a6322:	add    rax,rdx
  6a6325:	add    rax,rax
  6a6328:	add    rax,rdx
  6a632b:	shl    rax,0x5
  6a632f:	add    rax,0xd0
  6a6335:	add    rax,QWORD PTR [rbp-0x3c8]
  6a633c:	lea    rdx,[rax+0x8]
  6a6340:	mov    esi,DWORD PTR [rbp-0x3d8]
  6a6346:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a634d:	mov    r9d,0x1
  6a6353:	mov    r8,rdx
  6a6356:	mov    ecx,0x0
  6a635b:	lea    rdx,[rip+0xd0dfe3]        # 0x13b4345
  6a6362:	mov    rdi,rax
  6a6365:	call   rbx
  6a6367:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a636e:	mov    rax,QWORD PTR [rax]
  6a6371:	add    rax,0x48
  6a6375:	mov    rbx,QWORD PTR [rax]
  6a6378:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a637e:	movsxd rdx,eax
  6a6381:	mov    rax,rdx
  6a6384:	shl    rax,0x2
  6a6388:	add    rax,rdx
  6a638b:	add    rax,rax
  6a638e:	add    rax,rdx
  6a6391:	shl    rax,0x5
  6a6395:	add    rax,0xc8
  6a639b:	add    rax,QWORD PTR [rbp-0x3c8]
  6a63a2:	lea    rdx,[rax+0x8]
  6a63a6:	mov    esi,DWORD PTR [rbp-0x3d8]
  6a63ac:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a63b3:	mov    r9d,0x1
  6a63b9:	mov    r8,rdx
  6a63bc:	mov    ecx,0x64
  6a63c1:	lea    rdx,[rip+0xd0df87]        # 0x13b434f
  6a63c8:	mov    rdi,rax
  6a63cb:	call   rbx
  6a63cd:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a63d4:	mov    rax,QWORD PTR [rax]
  6a63d7:	add    rax,0x48
  6a63db:	mov    rbx,QWORD PTR [rax]
  6a63de:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a63e4:	movsxd rdx,eax
  6a63e7:	mov    rax,rdx
  6a63ea:	shl    rax,0x2
  6a63ee:	add    rax,rdx
  6a63f1:	add    rax,rax
  6a63f4:	add    rax,rdx
  6a63f7:	shl    rax,0x5
  6a63fb:	add    rax,0xd4
  6a6401:	add    rax,QWORD PTR [rbp-0x3c8]
  6a6408:	lea    rdx,[rax+0x8]
  6a640c:	mov    esi,DWORD PTR [rbp-0x3d8]
  6a6412:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a6419:	mov    r9d,0x1
  6a641f:	mov    r8,rdx
  6a6422:	mov    ecx,0x0
  6a6427:	lea    rdx,[rip+0xd0df2c]        # 0x13b435a
  6a642e:	mov    rdi,rax
  6a6431:	call   rbx
  6a6433:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a643a:	mov    rax,QWORD PTR [rax]
  6a643d:	add    rax,0x48
  6a6441:	mov    rbx,QWORD PTR [rax]
  6a6444:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a644a:	movsxd rdx,eax
  6a644d:	mov    rax,rdx
  6a6450:	shl    rax,0x2
  6a6454:	add    rax,rdx
  6a6457:	add    rax,rax
  6a645a:	add    rax,rdx
  6a645d:	shl    rax,0x5
  6a6461:	add    rax,0xcc
  6a6467:	add    rax,QWORD PTR [rbp-0x3c8]
  6a646e:	lea    rdx,[rax+0x8]
  6a6472:	mov    esi,DWORD PTR [rbp-0x3d8]
  6a6478:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a647f:	mov    r9d,0x1
  6a6485:	mov    r8,rdx
  6a6488:	mov    ecx,0x64
  6a648d:	lea    rdx,[rip+0xd0ded3]        # 0x13b4367
  6a6494:	mov    rdi,rax
  6a6497:	call   rbx
  6a6499:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a64a0:	mov    rax,QWORD PTR [rax]
  6a64a3:	add    rax,0x48
  6a64a7:	mov    rbx,QWORD PTR [rax]
  6a64aa:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a64b0:	movsxd rdx,eax
  6a64b3:	mov    rax,rdx
  6a64b6:	shl    rax,0x2
  6a64ba:	add    rax,rdx
  6a64bd:	add    rax,rax
  6a64c0:	add    rax,rdx
  6a64c3:	shl    rax,0x5
  6a64c7:	add    rax,0xe4
  6a64cd:	add    rax,QWORD PTR [rbp-0x3c8]
  6a64d4:	lea    rdx,[rax+0x8]
  6a64d8:	mov    esi,DWORD PTR [rbp-0x3d8]
  6a64de:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a64e5:	mov    r9d,0x1
  6a64eb:	mov    r8,rdx
  6a64ee:	mov    ecx,0x0
  6a64f3:	lea    rdx,[rip+0xd0de7b]        # 0x13b4375
  6a64fa:	mov    rdi,rax
  6a64fd:	call   rbx
  6a64ff:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a6506:	mov    rax,QWORD PTR [rax]
  6a6509:	add    rax,0x48
  6a650d:	mov    rbx,QWORD PTR [rax]
  6a6510:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a6516:	movsxd rdx,eax
  6a6519:	mov    rax,rdx
  6a651c:	shl    rax,0x2
  6a6520:	add    rax,rdx
  6a6523:	add    rax,rax
  6a6526:	add    rax,rdx
  6a6529:	shl    rax,0x5
  6a652d:	add    rax,0x18c
  6a6533:	add    rax,QWORD PTR [rbp-0x3c8]
  6a653a:	lea    rdx,[rax+0x8]
  6a653e:	mov    esi,DWORD PTR [rbp-0x3d8]
  6a6544:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a654b:	mov    r9d,0x1
  6a6551:	mov    r8,rdx
  6a6554:	mov    ecx,0x0
  6a6559:	lea    rdx,[rip+0xd0de27]        # 0x13b4387
  6a6560:	mov    rdi,rax
  6a6563:	call   rbx
  6a6565:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a656c:	mov    rax,QWORD PTR [rax]
  6a656f:	add    rax,0x48
  6a6573:	mov    rbx,QWORD PTR [rax]
  6a6576:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a657c:	movsxd rdx,eax
  6a657f:	mov    rax,rdx
  6a6582:	shl    rax,0x2
  6a6586:	add    rax,rdx
  6a6589:	add    rax,rax
  6a658c:	add    rax,rdx
  6a658f:	shl    rax,0x5
  6a6593:	add    rax,0x190
  6a6599:	add    rax,QWORD PTR [rbp-0x3c8]
  6a65a0:	lea    rdx,[rax+0x8]
  6a65a4:	mov    esi,DWORD PTR [rbp-0x3d8]
  6a65aa:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a65b1:	mov    r9d,0x1
  6a65b7:	mov    r8,rdx
  6a65ba:	mov    ecx,0x0
  6a65bf:	lea    rdx,[rip+0xd0ddcb]        # 0x13b4391
  6a65c6:	mov    rdi,rax
  6a65c9:	call   rbx
  6a65cb:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a65d2:	mov    rax,QWORD PTR [rax]
  6a65d5:	add    rax,0x48
  6a65d9:	mov    rbx,QWORD PTR [rax]
  6a65dc:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a65e2:	movsxd rdx,eax
  6a65e5:	mov    rax,rdx
  6a65e8:	shl    rax,0x2
  6a65ec:	add    rax,rdx
  6a65ef:	add    rax,rax
  6a65f2:	add    rax,rdx
  6a65f5:	shl    rax,0x5
  6a65f9:	add    rax,0x194
  6a65ff:	add    rax,QWORD PTR [rbp-0x3c8]
  6a6606:	lea    rdx,[rax+0x8]
  6a660a:	mov    esi,DWORD PTR [rbp-0x3d8]
  6a6610:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a6617:	mov    r9d,0x1
  6a661d:	mov    r8,rdx
  6a6620:	mov    ecx,0x0
  6a6625:	lea    rdx,[rip+0xd0dd78]        # 0x13b43a4
  6a662c:	mov    rdi,rax
  6a662f:	call   rbx
  6a6631:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a6638:	mov    rax,QWORD PTR [rax]
  6a663b:	add    rax,0x48
  6a663f:	mov    rbx,QWORD PTR [rax]
  6a6642:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a6648:	movsxd rdx,eax
  6a664b:	mov    rax,rdx
  6a664e:	shl    rax,0x2
  6a6652:	add    rax,rdx
  6a6655:	add    rax,rax
  6a6658:	add    rax,rdx
  6a665b:	add    rax,0x1
  6a665f:	shl    rax,0x5
  6a6663:	add    rax,0x90
  6a6669:	add    rax,QWORD PTR [rbp-0x3c8]
  6a6670:	lea    rdx,[rax+0x8]
  6a6674:	mov    esi,DWORD PTR [rbp-0x3d8]
  6a667a:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a6681:	mov    r9d,0x1
  6a6687:	mov    r8,rdx
  6a668a:	mov    ecx,0x0
  6a668f:	lea    rdx,[rip+0xd0dd1d]        # 0x13b43b3
  6a6696:	mov    rdi,rax
  6a6699:	call   rbx
  6a669b:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a66a1:	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a66a8:	movsxd rdx,eax
  6a66ab:	mov    rax,rdx
  6a66ae:	shl    rax,0x2
  6a66b2:	add    rax,rdx
  6a66b5:	add    rax,rax
  6a66b8:	add    rax,rdx
  6a66bb:	shl    rax,0x5
  6a66bf:	lea    rax,[rcx+rax*1]
  6a66c3:	add    rax,0xa0
  6a66c9:	mov    DWORD PTR [rax+0x8],0x0
  6a66d0:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a66d6:	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a66dd:	movsxd rdx,eax
  6a66e0:	mov    rax,rdx
  6a66e3:	shl    rax,0x2
  6a66e7:	add    rax,rdx
  6a66ea:	add    rax,rax
  6a66ed:	add    rax,rdx
  6a66f0:	shl    rax,0x5
  6a66f4:	lea    rax,[rcx+rax*1]
  6a66f8:	add    rax,0xa4
  6a66fe:	mov    DWORD PTR [rax+0x8],0x0
  6a6705:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a670c:	mov    rax,QWORD PTR [rax]
  6a670f:	add    rax,0x30
  6a6713:	mov    rax,QWORD PTR [rax]
  6a6716:	lea    rdx,[rbp-0x40]
  6a671a:	mov    esi,DWORD PTR [rbp-0x3d8]
  6a6720:	mov    rbx,QWORD PTR [rbp-0x3d0]
  6a6727:	mov    DWORD PTR [rsp],0x1
  6a672e:	mov    r9d,0x8
  6a6734:	mov    r8,rdx
  6a6737:	lea    rcx,[rip+0xd0dc80]        # 0x13b43be
  6a673e:	lea    rdx,[rip+0xd0dc7a]        # 0x13b43bf
  6a6745:	mov    rdi,rbx
  6a6748:	call   rax
  6a674a:	lea    rax,[rbp-0x40]
  6a674e:	lea    rsi,[rip+0xd0dc77]        # 0x13b43cc
  6a6755:	mov    rdi,rax
  6a6758:	call   0x44b208
  6a675d:	mov    QWORD PTR [rbp-0x38],rax
  6a6761:	cmp    QWORD PTR [rbp-0x38],0x0
  6a6766:	setne  al
  6a6769:	test   al,al
  6a676b:	je     0x6a6878
  6a6771:	mov    r12d,DWORD PTR [rbp-0x3d4]
  6a6778:	mov    rax,QWORD PTR [rbp-0x38]
  6a677c:	mov    rdi,rax
  6a677f:	call   0x44b298
  6a6784:	mov    ecx,eax
  6a6786:	mov    rbx,QWORD PTR [rbp-0x3c8]
  6a678d:	movsxd rdx,r12d
  6a6790:	mov    rax,rdx
  6a6793:	shl    rax,0x2
  6a6797:	add    rax,rdx
  6a679a:	add    rax,rax
  6a679d:	add    rax,rdx
  6a67a0:	shl    rax,0x5
  6a67a4:	lea    rax,[rbx+rax*1]
  6a67a8:	add    rax,0xa0
  6a67ae:	mov    DWORD PTR [rax+0x8],ecx
  6a67b1:	lea    rsi,[rip+0xd0dc14]        # 0x13b43cc
  6a67b8:	mov    edi,0x0
  6a67bd:	call   0x44b208
  6a67c2:	mov    QWORD PTR [rbp-0x38],rax
  6a67c6:	cmp    QWORD PTR [rbp-0x38],0x0
  6a67cb:	setne  al
  6a67ce:	test   al,al
  6a67d0:	je     0x6a6878
  6a67d6:	mov    esi,DWORD PTR [rbp-0x3d4]
  6a67dc:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a67e2:	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a67e9:	movsxd rdx,eax
  6a67ec:	mov    rax,rdx
  6a67ef:	shl    rax,0x2
  6a67f3:	add    rax,rdx
  6a67f6:	add    rax,rax
  6a67f9:	add    rax,rdx
  6a67fc:	shl    rax,0x5
  6a6800:	lea    rax,[rcx+rax*1]
  6a6804:	add    rax,0xa0
  6a680a:	mov    ecx,DWORD PTR [rax+0x8]
  6a680d:	mov    rbx,QWORD PTR [rbp-0x3c8]
  6a6814:	movsxd rdx,esi
  6a6817:	mov    rax,rdx
  6a681a:	shl    rax,0x2
  6a681e:	add    rax,rdx
  6a6821:	add    rax,rax
  6a6824:	add    rax,rdx
  6a6827:	shl    rax,0x5
  6a682b:	lea    rax,[rbx+rax*1]
  6a682f:	add    rax,0xa4
  6a6835:	mov    DWORD PTR [rax+0x8],ecx
  6a6838:	mov    r12d,DWORD PTR [rbp-0x3d4]
  6a683f:	mov    rax,QWORD PTR [rbp-0x38]
  6a6843:	mov    rdi,rax
  6a6846:	call   0x44b298
  6a684b:	mov    ecx,eax
  6a684d:	mov    rbx,QWORD PTR [rbp-0x3c8]
  6a6854:	movsxd rdx,r12d
  6a6857:	mov    rax,rdx
  6a685a:	shl    rax,0x2
  6a685e:	add    rax,rdx
  6a6861:	add    rax,rax
  6a6864:	add    rax,rdx
  6a6867:	shl    rax,0x5
  6a686b:	lea    rax,[rbx+rax*1]
  6a686f:	add    rax,0xa0
  6a6875:	mov    DWORD PTR [rax+0x8],ecx
  6a6878:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a687e:	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a6885:	movsxd rdx,eax
  6a6888:	mov    rax,rdx
  6a688b:	shl    rax,0x2
  6a688f:	add    rax,rdx
  6a6892:	add    rax,rax
  6a6895:	add    rax,rdx
  6a6898:	shl    rax,0x5
  6a689c:	lea    rax,[rcx+rax*1]
  6a68a0:	add    rax,0x100
  6a68a6:	mov    DWORD PTR [rax+0x8],0xffffffff
  6a68ad:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a68b3:	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a68ba:	movsxd rdx,eax
  6a68bd:	mov    rax,rdx
  6a68c0:	shl    rax,0x2
  6a68c4:	add    rax,rdx
  6a68c7:	add    rax,rax
  6a68ca:	add    rax,rdx
  6a68cd:	shl    rax,0x5
  6a68d1:	lea    rax,[rcx+rax*1]
  6a68d5:	add    rax,0x104
  6a68db:	mov    DWORD PTR [rax+0x8],0xffffffff
  6a68e2:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a68e8:	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a68ef:	movsxd rdx,eax
  6a68f2:	mov    rax,rdx
  6a68f5:	shl    rax,0x2
  6a68f9:	add    rax,rdx
  6a68fc:	add    rax,rax
  6a68ff:	add    rax,rdx
  6a6902:	shl    rax,0x5
  6a6906:	lea    rax,[rcx+rax*1]
  6a690a:	add    rax,0x108
  6a6910:	mov    DWORD PTR [rax+0x8],0xffffffff
  6a6917:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a691d:	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a6924:	movsxd rdx,eax
  6a6927:	mov    rax,rdx
  6a692a:	shl    rax,0x2
  6a692e:	add    rax,rdx
  6a6931:	add    rax,rax
  6a6934:	add    rax,rdx
  6a6937:	shl    rax,0x5
  6a693b:	lea    rax,[rcx+rax*1]
  6a693f:	add    rax,0x110
  6a6945:	mov    DWORD PTR [rax+0x8],0xffffffff
  6a694c:	mov    DWORD PTR [rbp-0x24],0x1
  6a6953:	jmp    0x6a6be1
  6a6958:	mov    edx,DWORD PTR [rbp-0x24]
  6a695b:	lea    rax,[rbp-0x50]
  6a695f:	lea    rsi,[rip+0xd0da68]        # 0x13b43ce
  6a6966:	mov    rdi,rax
  6a6969:	mov    eax,0x0
  6a696e:	call   0x44bfb8
  6a6973:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a697a:	mov    rax,QWORD PTR [rax]
  6a697d:	add    rax,0x30
  6a6981:	mov    rax,QWORD PTR [rax]
  6a6984:	lea    rcx,[rbp-0x3c0]
  6a698b:	lea    rdx,[rbp-0x50]
  6a698f:	mov    esi,DWORD PTR [rbp-0x3d8]
  6a6995:	mov    rbx,QWORD PTR [rbp-0x3d0]
  6a699c:	mov    DWORD PTR [rsp],0x1
  6a69a3:	mov    r9d,0x20
  6a69a9:	mov    r8,rcx
  6a69ac:	lea    rcx,[rip+0xd0da0b]        # 0x13b43be
  6a69b3:	mov    rdi,rbx
  6a69b6:	call   rax
  6a69b8:	movzx  eax,BYTE PTR [rbp-0x3c0]
  6a69bf:	test   al,al
  6a69c1:	je     0x6a6bdc
  6a69c7:	mov    edx,DWORD PTR [rbp-0x24]
  6a69ca:	lea    rax,[rbp-0x50]
  6a69ce:	lea    rsi,[rip+0xd0da09]        # 0x13b43de
  6a69d5:	mov    rdi,rax
  6a69d8:	mov    eax,0x0
  6a69dd:	call   0x44bfb8
  6a69e2:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a69e9:	mov    rax,QWORD PTR [rax]
  6a69ec:	add    rax,0x48
  6a69f0:	mov    rax,QWORD PTR [rax]
  6a69f3:	lea    rcx,[rbp-0x54]
  6a69f7:	lea    rdx,[rbp-0x50]
  6a69fb:	mov    esi,DWORD PTR [rbp-0x3d8]
  6a6a01:	mov    rbx,QWORD PTR [rbp-0x3d0]
  6a6a08:	mov    r9d,0x1
  6a6a0e:	mov    r8,rcx
  6a6a11:	mov    ecx,0x0
  6a6a16:	mov    rdi,rbx
  6a6a19:	call   rax
  6a6a1b:	mov    DWORD PTR [rbp-0x20],0x0
  6a6a22:	jmp    0x6a6a98
  6a6a24:	mov    eax,DWORD PTR [rbp-0x20]
  6a6a27:	cdqe
  6a6a29:	mov    rdx,rax
  6a6a2c:	shl    rdx,0x5
  6a6a30:	lea    rax,[rip+0xd0e009]        # 0x13b4a40
  6a6a37:	lea    rax,[rdx+rax*1]
  6a6a3b:	mov    rdx,rax
  6a6a3e:	lea    rax,[rbp-0x3c0]
  6a6a45:	mov    rsi,rdx
  6a6a48:	mov    rdi,rax
  6a6a4b:	call   0x44bc18
  6a6a50:	test   eax,eax
  6a6a52:	jne    0x6a6a94
  6a6a54:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a6a5a:	mov    edx,DWORD PTR [rbp-0x20]
  6a6a5d:	add    edx,0x1
  6a6a60:	mov    ebx,DWORD PTR [rbp-0x54]
  6a6a63:	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a6a6a:	movsxd rsi,edx
  6a6a6d:	movsxd rdx,eax
  6a6a70:	mov    rax,rdx
  6a6a73:	shl    rax,0x2
  6a6a77:	add    rax,rdx
  6a6a7a:	add    rax,rax
  6a6a7d:	add    rax,rdx
  6a6a80:	shl    rax,0x3
  6a6a84:	add    rax,rsi
  6a6a87:	add    rax,0x24
  6a6a8b:	mov    DWORD PTR [rcx+rax*4+0x8],ebx
  6a6a8f:	jmp    0x6a6bdd
  6a6a94:	add    DWORD PTR [rbp-0x20],0x1
  6a6a98:	cmp    DWORD PTR [rbp-0x20],0x17
  6a6a9c:	setle  al
  6a6a9f:	test   al,al
  6a6aa1:	jne    0x6a6a24
  6a6aa3:	mov    DWORD PTR [rbp-0x20],0x0
  6a6aaa:	jmp    0x6a6b20
  6a6aac:	mov    eax,DWORD PTR [rbp-0x20]
  6a6aaf:	cdqe
  6a6ab1:	mov    rdx,rax
  6a6ab4:	shl    rdx,0x5
  6a6ab8:	lea    rax,[rip+0xd0e281]        # 0x13b4d40
  6a6abf:	lea    rax,[rdx+rax*1]
  6a6ac3:	mov    rdx,rax
  6a6ac6:	lea    rax,[rbp-0x3c0]
  6a6acd:	mov    rsi,rdx
  6a6ad0:	mov    rdi,rax
  6a6ad3:	call   0x44bc18
  6a6ad8:	test   eax,eax
  6a6ada:	jne    0x6a6b1c
  6a6adc:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a6ae2:	mov    edx,DWORD PTR [rbp-0x20]
  6a6ae5:	add    edx,0x19
  6a6ae8:	mov    ebx,DWORD PTR [rbp-0x54]
  6a6aeb:	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a6af2:	movsxd rsi,edx
  6a6af5:	movsxd rdx,eax
  6a6af8:	mov    rax,rdx
  6a6afb:	shl    rax,0x2
  6a6aff:	add    rax,rdx
  6a6b02:	add    rax,rax
  6a6b05:	add    rax,rdx
  6a6b08:	shl    rax,0x3
  6a6b0c:	add    rax,rsi
  6a6b0f:	add    rax,0x24
  6a6b13:	mov    DWORD PTR [rcx+rax*4+0x8],ebx
  6a6b17:	jmp    0x6a6bdd
  6a6b1c:	add    DWORD PTR [rbp-0x20],0x1
  6a6b20:	cmp    DWORD PTR [rbp-0x20],0x25
  6a6b24:	setle  al
  6a6b27:	test   al,al
  6a6b29:	jne    0x6a6aac
  6a6b2b:	mov    DWORD PTR [rbp-0x20],0x0
  6a6b32:	jmp    0x6a6bcb
  6a6b37:	mov    eax,DWORD PTR [rbp-0x20]
  6a6b3a:	cdqe
  6a6b3c:	mov    rdx,rax
  6a6b3f:	shl    rdx,0x6
  6a6b43:	lea    rax,[rip+0xd0e6b6]        # 0x13b5200
  6a6b4a:	lea    rax,[rdx+rax*1]
  6a6b4e:	mov    rdx,rax
  6a6b51:	lea    rax,[rbp-0x3c0]
  6a6b58:	mov    rsi,rdx
  6a6b5b:	mov    rdi,rax
  6a6b5e:	call   0x44bc18
  6a6b63:	test   eax,eax
  6a6b65:	jne    0x6a6bc7
  6a6b67:	cmp    DWORD PTR [rbp-0x20],0xc
  6a6b6b:	jle    0x6a6b8a
  6a6b6d:	cmp    DWORD PTR [rbp-0x20],0x18
  6a6b71:	jg     0x6a6b8a
  6a6b73:	mov    eax,DWORD PTR [rbp-0x20]
  6a6b76:	sub    eax,0xd
  6a6b79:	mov    rdx,QWORD PTR [rbp-0x3c8]
  6a6b80:	cdqe
  6a6b82:	mov    BYTE PTR [rdx+rax*1+0x1d78],0x1
  6a6b8a:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a6b90:	mov    edx,DWORD PTR [rbp-0x20]
  6a6b93:	add    edx,0x3f
  6a6b96:	mov    ebx,DWORD PTR [rbp-0x54]
  6a6b99:	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a6ba0:	movsxd rsi,edx
  6a6ba3:	movsxd rdx,eax
  6a6ba6:	mov    rax,rdx
  6a6ba9:	shl    rax,0x2
  6a6bad:	add    rax,rdx
  6a6bb0:	add    rax,rax
  6a6bb3:	add    rax,rdx
  6a6bb6:	shl    rax,0x3
  6a6bba:	add    rax,rsi
  6a6bbd:	add    rax,0x24
  6a6bc1:	mov    DWORD PTR [rcx+rax*4+0x8],ebx
  6a6bc5:	jmp    0x6a6bdd
  6a6bc7:	add    DWORD PTR [rbp-0x20],0x1
  6a6bcb:	cmp    DWORD PTR [rbp-0x20],0x18
  6a6bcf:	setle  al
  6a6bd2:	test   al,al
  6a6bd4:	jne    0x6a6b37
  6a6bda:	jmp    0x6a6bdd
  6a6bdc:	nop
  6a6bdd:	add    DWORD PTR [rbp-0x24],0x1
  6a6be1:	cmp    DWORD PTR [rbp-0x24],0x14
  6a6be5:	setle  al
  6a6be8:	test   al,al
  6a6bea:	jne    0x6a6958
  6a6bf0:	mov    QWORD PTR [rbp-0x160],0x0
  6a6bfb:	lea    rdx,[rbp-0x158]
  6a6c02:	mov    eax,0x0
  6a6c07:	mov    ecx,0x1f
  6a6c0c:	mov    rdi,rdx
  6a6c0f:	rep stos QWORD PTR es:[rdi],rax
  6a6c12:	mov    rdx,rdi
  6a6c15:	mov    DWORD PTR [rdx],eax
  6a6c17:	add    rdx,0x4
  6a6c1b:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a6c22:	mov    rax,QWORD PTR [rax]
  6a6c25:	add    rax,0x30
  6a6c29:	mov    rax,QWORD PTR [rax]
  6a6c2c:	lea    rdx,[rbp-0x160]
  6a6c33:	mov    esi,DWORD PTR [rbp-0x3d8]
  6a6c39:	mov    rbx,QWORD PTR [rbp-0x3d0]
  6a6c40:	mov    DWORD PTR [rsp],0x1
  6a6c47:	mov    r9d,0x104
  6a6c4d:	mov    r8,rdx
  6a6c50:	lea    rcx,[rip+0xd0d767]        # 0x13b43be
  6a6c57:	lea    rdx,[rip+0xd0d78f]        # 0x13b43ed
  6a6c5e:	mov    rdi,rbx
  6a6c61:	call   rax
  6a6c63:	movzx  eax,BYTE PTR [rbp-0x160]
  6a6c6a:	test   al,al
  6a6c6c:	je     0x6a7138
  6a6c72:	mov    QWORD PTR [rbp-0x30],0x0
  6a6c7a:	lea    rax,[rbp-0x160]
  6a6c81:	mov    rsi,rax
  6a6c84:	mov    rax,QWORD PTR [rip+0x17e6615]        # 0x1e8d2a0
  6a6c8b:	mov    rdi,rax
  6a6c8e:	call   0x6f648c
  6a6c93:	mov    QWORD PTR [rbp-0x30],rax
  6a6c97:	cmp    QWORD PTR [rbp-0x30],0x0
  6a6c9c:	jne    0x6a6cdf
  6a6c9e:	mov    rax,QWORD PTR [rbp-0x3c8]
  6a6ca5:	mov    eax,DWORD PTR [rax+0x8]
  6a6ca8:	mov    esi,eax
  6a6caa:	mov    rax,QWORD PTR [rip+0x17e6c6f]        # 0x1e8d920
  6a6cb1:	mov    rdi,rax
  6a6cb4:	call   0x5d733c
  6a6cb9:	mov    rdx,rax
  6a6cbc:	mov    rax,QWORD PTR [rip+0x17e64fd]        # 0x1e8d1c0
  6a6cc3:	lea    rax,[rax+0x35200]
  6a6cca:	mov    rsi,rdx
  6a6ccd:	mov    rdi,rax
  6a6cd0:	mov    eax,0x0
  6a6cd5:	call   0x44ae68
  6a6cda:	jmp    0x6a7139
  6a6cdf:	mov    DWORD PTR [rbp-0x1c],0x0
  6a6ce6:	jmp    0x6a6f6f
  6a6ceb:	mov    DWORD PTR [rbp-0x18],0x1
  6a6cf2:	mov    DWORD PTR [rbp-0x58],0x0
  6a6cf9:	lea    rdx,[rbp-0x58]
  6a6cfd:	mov    rax,QWORD PTR [rbp-0x30]
  6a6d01:	mov    rsi,rdx
  6a6d04:	mov    rdi,rax
  6a6d07:	call   0xf6794e
  6a6d0c:	mov    rax,QWORD PTR [rbp-0x30]
  6a6d10:	mov    rax,QWORD PTR [rax]
  6a6d13:	add    rax,0x38
  6a6d17:	mov    rbx,QWORD PTR [rax]
  6a6d1a:	mov    eax,DWORD PTR [rbp-0x1c]
  6a6d1d:	cdqe
  6a6d1f:	mov    rdx,rax
  6a6d22:	shl    rdx,0x5
  6a6d26:	lea    rax,[rip+0xd0dc53]        # 0x13b4980
  6a6d2d:	lea    rax,[rdx+rax*1]
  6a6d31:	mov    rcx,rax
  6a6d34:	mov    esi,DWORD PTR [rbp-0x18]
  6a6d37:	mov    rax,QWORD PTR [rbp-0x30]
  6a6d3b:	mov    edx,DWORD PTR [rbp-0x3d4]
  6a6d41:	mov    DWORD PTR [rsp],edx
  6a6d44:	mov    r9d,esi
  6a6d47:	mov    r8,rcx
  6a6d4a:	lea    rcx,[rip+0xd0d6a9]        # 0x13b43fa
  6a6d51:	mov    edx,0x1
  6a6d56:	lea    rsi,[rip+0xd0d6a1]        # 0x13b43fe
  6a6d5d:	mov    rdi,rax
  6a6d60:	mov    eax,0x0
  6a6d65:	call   rbx
  6a6d67:	test   eax,eax
  6a6d69:	setne  al
  6a6d6c:	mov    BYTE PTR [rbp-0x11],al
  6a6d6f:	movzx  eax,BYTE PTR [rbp-0x11]
  6a6d73:	xor    eax,0x1
  6a6d76:	test   al,al
  6a6d78:	je     0x6a6dbd
  6a6d7a:	mov    eax,DWORD PTR [rbp-0x1c]
  6a6d7d:	cdqe
  6a6d7f:	mov    rdx,rax
  6a6d82:	shl    rdx,0x5
  6a6d86:	lea    rax,[rip+0xd0dbf3]        # 0x13b4980
  6a6d8d:	lea    rax,[rdx+rax*1]
  6a6d91:	lea    rbx,[rbp-0x160]
  6a6d98:	mov    ecx,DWORD PTR [rbp-0x3d4]
  6a6d9e:	mov    edx,DWORD PTR [rbp-0x18]
  6a6da1:	mov    r8,rbx
  6a6da4:	mov    rsi,rax
  6a6da7:	lea    rdi,[rip+0xd0d662]        # 0x13b4410
  6a6dae:	mov    eax,0x0
  6a6db3:	call   0x44ae68
  6a6db8:	jmp    0x6a6f6b
  6a6dbd:	mov    rax,QWORD PTR [rbp-0x30]
  6a6dc1:	mov    esi,0xffffffff
  6a6dc6:	mov    rdi,rax
  6a6dc9:	call   0x4b9d40
  6a6dce:	cmp    eax,0x1
  6a6dd1:	sete   al
  6a6dd4:	test   al,al
  6a6dd6:	je     0x6a6e22
  6a6dd8:	mov    rax,QWORD PTR [rbp-0x30]
  6a6ddc:	mov    rdi,rax
  6a6ddf:	call   0x6b1366
  6a6de4:	mov    edx,eax
  6a6de6:	mov    rax,QWORD PTR [rbp-0x30]
  6a6dea:	mov    esi,edx
  6a6dec:	mov    rdi,rax
  6a6def:	call   0x4b9e24
  6a6df4:	movsd  xmm1,QWORD PTR [rip+0xd19404]        # 0x13c0200
  6a6dfc:	ucomisd xmm0,xmm1
  6a6e00:	sete   al
  6a6e03:	setnp  dl
  6a6e06:	and    eax,edx
  6a6e08:	test   al,al
  6a6e0a:	je     0x6a6e22
  6a6e0c:	mov    edx,DWORD PTR [rbp-0x58]
  6a6e0f:	mov    rax,QWORD PTR [rbp-0x30]
  6a6e13:	mov    esi,edx
  6a6e15:	mov    rdi,rax
  6a6e18:	call   0xf6798e
  6a6e1d:	jmp    0x6a6f6b
  6a6e22:	mov    rax,QWORD PTR [rbp-0x30]
  6a6e26:	mov    esi,0xffffffff
  6a6e2b:	mov    rdi,rax
  6a6e2e:	call   0x4b9d40
  6a6e33:	cmp    eax,0x2
  6a6e36:	setne  al
  6a6e39:	test   al,al
  6a6e3b:	je     0x6a6ed6
  6a6e41:	mov    eax,DWORD PTR [rbp-0x1c]
  6a6e44:	cdqe
  6a6e46:	mov    rdx,rax
  6a6e49:	shl    rdx,0x5
  6a6e4d:	lea    rax,[rip+0xd0db2c]        # 0x13b4980
  6a6e54:	lea    rax,[rdx+rax*1]
  6a6e58:	mov    rdx,rax
  6a6e5b:	lea    rsi,[rbp-0x160]
  6a6e62:	mov    ebx,DWORD PTR [rbp-0x3d4]
  6a6e68:	mov    ecx,DWORD PTR [rbp-0x18]
  6a6e6b:	lea    rax,[rbp-0x3c0]
  6a6e72:	mov    r9,rsi
  6a6e75:	mov    r8d,ebx
  6a6e78:	lea    rsi,[rip+0xd0d5c9]        # 0x13b4448
  6a6e7f:	mov    rdi,rax
  6a6e82:	mov    eax,0x0
  6a6e87:	call   0x44bfb8
  6a6e8c:	mov    edx,DWORD PTR [rbp-0x58]
  6a6e8f:	mov    rax,QWORD PTR [rbp-0x30]
  6a6e93:	mov    esi,edx
  6a6e95:	mov    rdi,rax
  6a6e98:	call   0xf6798e
  6a6e9d:	lea    rax,[rbp-0x3c0]
  6a6ea4:	mov    rdi,rax
  6a6ea7:	mov    eax,0x0
  6a6eac:	call   0xf5ef64
  6a6eb1:	lea    rax,[rbp-0x3c0]
  6a6eb8:	mov    rdi,rax
  6a6ebb:	call   0x44bf68
  6a6ec0:	mov    edx,DWORD PTR [rbp-0x58]
  6a6ec3:	mov    rax,QWORD PTR [rbp-0x30]
  6a6ec7:	mov    esi,edx
  6a6ec9:	mov    rdi,rax
  6a6ecc:	call   0xf6798e
  6a6ed1:	jmp    0x6a7139
  6a6ed6:	mov    rax,QWORD PTR [rbp-0x30]
  6a6eda:	mov    rdi,rax
  6a6edd:	call   0x6b1366
  6a6ee2:	mov    edx,eax
  6a6ee4:	mov    rax,QWORD PTR [rbp-0x30]
  6a6ee8:	mov    esi,edx
  6a6eea:	mov    rdi,rax
  6a6eed:	call   0x4b9e60
  6a6ef2:	mov    rdx,rax
  6a6ef5:	lea    rax,[rbp-0x290]
  6a6efc:	mov    rsi,rdx
  6a6eff:	mov    rdi,rax
  6a6f02:	call   0x44b3e8
  6a6f07:	mov    edx,DWORD PTR [rbp-0x58]
  6a6f0a:	mov    rax,QWORD PTR [rbp-0x30]
  6a6f0e:	mov    esi,edx
  6a6f10:	mov    rdi,rax
  6a6f13:	call   0xf6798e
  6a6f18:	cmp    DWORD PTR [rbp-0x1c],0x2
  6a6f1c:	jg     0x6a6f41
  6a6f1e:	mov    ebx,DWORD PTR [rbp-0x1c]
  6a6f21:	mov    ecx,DWORD PTR [rbp-0x3d4]
  6a6f27:	lea    rdx,[rbp-0x290]
  6a6f2e:	mov    rax,QWORD PTR [rbp-0x3c8]
  6a6f35:	mov    esi,ebx
  6a6f37:	mov    rdi,rax
  6a6f3a:	call   0x6a7146
  6a6f3f:	jmp    0x6a6f62
  6a6f41:	mov    ebx,DWORD PTR [rbp-0x1c]
  6a6f44:	mov    ecx,DWORD PTR [rbp-0x3d4]
  6a6f4a:	lea    rdx,[rbp-0x290]
  6a6f51:	mov    rax,QWORD PTR [rbp-0x3c8]
  6a6f58:	mov    esi,ebx
  6a6f5a:	mov    rdi,rax
  6a6f5d:	call   0x6a7396
  6a6f62:	add    DWORD PTR [rbp-0x18],0x1
  6a6f66:	jmp    0x6a6cf2
  6a6f6b:	add    DWORD PTR [rbp-0x1c],0x1
  6a6f6f:	cmp    DWORD PTR [rbp-0x1c],0x5
  6a6f73:	setle  al
  6a6f76:	test   al,al
  6a6f78:	jne    0x6a6ceb
  6a6f7e:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a6f84:	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a6f8b:	movsxd rdx,eax
  6a6f8e:	mov    rax,rdx
  6a6f91:	shl    rax,0x2
  6a6f95:	add    rax,rdx
  6a6f98:	add    rax,rax
  6a6f9b:	add    rax,rdx
  6a6f9e:	shl    rax,0x5
  6a6fa2:	lea    rax,[rcx+rax*1]
  6a6fa6:	add    rax,0x9c
  6a6fac:	mov    eax,DWORD PTR [rax+0x8]
  6a6faf:	test   eax,eax
  6a6fb1:	jle    0x6a7018
  6a6fb3:	mov    esi,DWORD PTR [rbp-0x3d4]
  6a6fb9:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a6fbf:	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a6fc6:	movsxd rdx,eax
  6a6fc9:	mov    rax,rdx
  6a6fcc:	shl    rax,0x2
  6a6fd0:	add    rax,rdx
  6a6fd3:	add    rax,rax
  6a6fd6:	add    rax,rdx
  6a6fd9:	shl    rax,0x5
  6a6fdd:	lea    rax,[rcx+rax*1]
  6a6fe1:	add    rax,0x9c
  6a6fe7:	mov    eax,DWORD PTR [rax+0x8]
  6a6fea:	lea    ecx,[rax+0x20]
  6a6fed:	mov    rbx,QWORD PTR [rbp-0x3c8]
  6a6ff4:	movsxd rdx,esi
  6a6ff7:	mov    rax,rdx
  6a6ffa:	shl    rax,0x2
  6a6ffe:	add    rax,rdx
  6a7001:	add    rax,rax
  6a7004:	add    rax,rdx
  6a7007:	shl    rax,0x5
  6a700b:	lea    rax,[rbx+rax*1]
  6a700f:	add    rax,0x9c
  6a7015:	mov    DWORD PTR [rax+0x8],ecx
  6a7018:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a701e:	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a7025:	movsxd rdx,eax
  6a7028:	mov    rax,rdx
  6a702b:	shl    rax,0x2
  6a702f:	add    rax,rdx
  6a7032:	add    rax,rax
  6a7035:	add    rax,rdx
  6a7038:	shl    rax,0x5
  6a703c:	lea    rax,[rcx+rax*1]
  6a7040:	add    rax,0xd8
  6a7046:	mov    eax,DWORD PTR [rax+0x8]
  6a7049:	test   eax,eax
  6a704b:	jle    0x6a70b2
  6a704d:	mov    esi,DWORD PTR [rbp-0x3d4]
  6a7053:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a7059:	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a7060:	movsxd rdx,eax
  6a7063:	mov    rax,rdx
  6a7066:	shl    rax,0x2
  6a706a:	add    rax,rdx
  6a706d:	add    rax,rax
  6a7070:	add    rax,rdx
  6a7073:	shl    rax,0x5
  6a7077:	lea    rax,[rcx+rax*1]
  6a707b:	add    rax,0xd8
  6a7081:	mov    eax,DWORD PTR [rax+0x8]
  6a7084:	lea    ecx,[rax-0x6]
  6a7087:	mov    rbx,QWORD PTR [rbp-0x3c8]
  6a708e:	movsxd rdx,esi
  6a7091:	mov    rax,rdx
  6a7094:	shl    rax,0x2
  6a7098:	add    rax,rdx
  6a709b:	add    rax,rax
  6a709e:	add    rax,rdx
  6a70a1:	shl    rax,0x5
  6a70a5:	lea    rax,[rbx+rax*1]
  6a70a9:	add    rax,0xd8
  6a70af:	mov    DWORD PTR [rax+0x8],ecx
  6a70b2:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a70b8:	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a70bf:	movsxd rdx,eax
  6a70c2:	mov    rax,rdx
  6a70c5:	shl    rax,0x2
  6a70c9:	add    rax,rdx
  6a70cc:	add    rax,rax
  6a70cf:	add    rax,rdx
  6a70d2:	shl    rax,0x5
  6a70d6:	lea    rax,[rcx+rax*1]
  6a70da:	add    rax,0xd8
  6a70e0:	mov    eax,DWORD PTR [rax+0x8]
  6a70e3:	test   eax,eax
  6a70e5:	jns    0x6a711c
  6a70e7:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a70ed:	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a70f4:	movsxd rdx,eax
  6a70f7:	mov    rax,rdx
  6a70fa:	shl    rax,0x2
  6a70fe:	add    rax,rdx
  6a7101:	add    rax,rax
  6a7104:	add    rax,rdx
  6a7107:	shl    rax,0x5
  6a710b:	lea    rax,[rcx+rax*1]
  6a710f:	add    rax,0xd8
  6a7115:	mov    DWORD PTR [rax+0x8],0x0
  6a711c:	mov    edx,DWORD PTR [rbp-0x3d4]
  6a7122:	mov    rax,QWORD PTR [rbp-0x3c8]
  6a7129:	mov    esi,edx
  6a712b:	mov    rdi,rax
  6a712e:	call   0x69dbec
  6a7133:	jmp    0x6a7139
  6a7135:	nop
  6a7136:	jmp    0x6a7139
  6a7138:	nop
  6a7139:	add    rsp,0x3e0
  6a7140:	pop    rbx
  6a7141:	pop    r12
  6a7143:	leave
  6a7144:	ret
  6a7145:	nop


# ARCHIVE ENTRY: evidence/function-6a7146.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000006a7146 <.data+0x2a7146>:
  6a7146:	push   rbp
  6a7147:	mov    rbp,rsp
  6a714a:	push   rbx
  6a714b:	sub    rsp,0x48
  6a714f:	mov    QWORD PTR [rbp-0x38],rdi
  6a7153:	mov    DWORD PTR [rbp-0x3c],esi
  6a7156:	mov    QWORD PTR [rbp-0x48],rdx
  6a715a:	mov    DWORD PTR [rbp-0x4c],ecx
  6a715d:	mov    rax,QWORD PTR [rbp-0x48]
  6a7161:	lea    rsi,[rip+0xd0d264]        # 0x13b43cc
  6a7168:	mov    rdi,rax
  6a716b:	call   0x44b208
  6a7170:	mov    QWORD PTR [rbp-0x30],rax
  6a7174:	lea    rsi,[rip+0xd0d251]        # 0x13b43cc
  6a717b:	mov    edi,0x0
  6a7180:	call   0x44b208
  6a7185:	mov    QWORD PTR [rbp-0x28],rax
  6a7189:	cmp    QWORD PTR [rbp-0x28],0x0
  6a718e:	je     0x6a71a1
  6a7190:	mov    rax,QWORD PTR [rbp-0x28]
  6a7194:	mov    rdi,rax
  6a7197:	call   0x44b298
  6a719c:	mov    DWORD PTR [rbp-0x20],eax
  6a719f:	jmp    0x6a71c5
  6a71a1:	mov    DWORD PTR [rbp-0x20],0x0
  6a71a8:	mov    rax,QWORD PTR [rbp-0x28]
  6a71ac:	mov    rdx,rax
  6a71af:	lea    rsi,[rip+0xd0d2d2]        # 0x13b4488
  6a71b6:	mov    edi,0x3
  6a71bb:	mov    eax,0x0
  6a71c0:	call   0xf6029c
  6a71c5:	mov    eax,DWORD PTR [rbp-0x3c]
  6a71c8:	cmp    eax,0x1
  6a71cb:	je     0x6a7267
  6a71d1:	cmp    eax,0x2
  6a71d4:	je     0x6a72ec
  6a71da:	test   eax,eax
  6a71dc:	jne    0x6a738f
  6a71e2:	mov    DWORD PTR [rbp-0x1c],0x0
  6a71e9:	jmp    0x6a7257
  6a71eb:	mov    eax,DWORD PTR [rbp-0x1c]
  6a71ee:	cdqe
  6a71f0:	mov    rdx,rax
  6a71f3:	shl    rdx,0x5
  6a71f7:	lea    rax,[rip+0xd0d842]        # 0x13b4a40
  6a71fe:	lea    rax,[rdx+rax*1]
  6a7202:	mov    rdx,rax
  6a7205:	mov    rax,QWORD PTR [rbp-0x30]
  6a7209:	mov    rsi,rdx
  6a720c:	mov    rdi,rax
  6a720f:	call   0x44bc18
  6a7214:	test   eax,eax
  6a7216:	jne    0x6a7253
  6a7218:	mov    eax,DWORD PTR [rbp-0x4c]
  6a721b:	mov    edx,DWORD PTR [rbp-0x1c]
  6a721e:	add    edx,0x1
  6a7221:	mov    rcx,QWORD PTR [rbp-0x38]
  6a7225:	movsxd rbx,edx
  6a7228:	movsxd rdx,eax
  6a722b:	mov    rax,rdx
  6a722e:	shl    rax,0x2
  6a7232:	add    rax,rdx
  6a7235:	add    rax,rax
  6a7238:	add    rax,rdx
  6a723b:	shl    rax,0x3
  6a723f:	add    rax,rbx
  6a7242:	lea    rdx,[rax+0x24]
  6a7246:	mov    eax,DWORD PTR [rbp-0x20]
  6a7249:	mov    DWORD PTR [rcx+rdx*4+0x8],eax
  6a724d:	nop
  6a724e:	jmp    0x6a738f
  6a7253:	add    DWORD PTR [rbp-0x1c],0x1
  6a7257:	cmp    DWORD PTR [rbp-0x1c],0x17
  6a725b:	setle  al
  6a725e:	test   al,al
  6a7260:	jne    0x6a71eb
  6a7262:	jmp    0x6a738f
  6a7267:	mov    DWORD PTR [rbp-0x18],0x0
  6a726e:	jmp    0x6a72dc
  6a7270:	mov    eax,DWORD PTR [rbp-0x18]
  6a7273:	cdqe
  6a7275:	mov    rdx,rax
  6a7278:	shl    rdx,0x5
  6a727c:	lea    rax,[rip+0xd0dabd]        # 0x13b4d40
  6a7283:	lea    rax,[rdx+rax*1]
  6a7287:	mov    rdx,rax
  6a728a:	mov    rax,QWORD PTR [rbp-0x30]
  6a728e:	mov    rsi,rdx
  6a7291:	mov    rdi,rax
  6a7294:	call   0x44bc18
  6a7299:	test   eax,eax
  6a729b:	jne    0x6a72d8
  6a729d:	mov    eax,DWORD PTR [rbp-0x4c]
  6a72a0:	mov    edx,DWORD PTR [rbp-0x18]
  6a72a3:	add    edx,0x19
  6a72a6:	mov    rcx,QWORD PTR [rbp-0x38]
  6a72aa:	movsxd rbx,edx
  6a72ad:	movsxd rdx,eax
  6a72b0:	mov    rax,rdx
  6a72b3:	shl    rax,0x2
  6a72b7:	add    rax,rdx
  6a72ba:	add    rax,rax
  6a72bd:	add    rax,rdx
  6a72c0:	shl    rax,0x3
  6a72c4:	add    rax,rbx
  6a72c7:	lea    rdx,[rax+0x24]
  6a72cb:	mov    eax,DWORD PTR [rbp-0x20]
  6a72ce:	mov    DWORD PTR [rcx+rdx*4+0x8],eax
  6a72d2:	nop
  6a72d3:	jmp    0x6a738f
  6a72d8:	add    DWORD PTR [rbp-0x18],0x1
  6a72dc:	cmp    DWORD PTR [rbp-0x18],0x25
  6a72e0:	setle  al
  6a72e3:	test   al,al
  6a72e5:	jne    0x6a7270
  6a72e7:	jmp    0x6a738f
  6a72ec:	mov    DWORD PTR [rbp-0x14],0x0
  6a72f3:	jmp    0x6a7380
  6a72f8:	mov    eax,DWORD PTR [rbp-0x14]
  6a72fb:	cdqe
  6a72fd:	mov    rdx,rax
  6a7300:	shl    rdx,0x6
  6a7304:	lea    rax,[rip+0xd0def5]        # 0x13b5200
  6a730b:	lea    rax,[rdx+rax*1]
  6a730f:	mov    rdx,rax
  6a7312:	mov    rax,QWORD PTR [rbp-0x30]
  6a7316:	mov    rsi,rdx
  6a7319:	mov    rdi,rax
  6a731c:	call   0x44bc18
  6a7321:	test   eax,eax
  6a7323:	jne    0x6a737c
  6a7325:	cmp    DWORD PTR [rbp-0x14],0xc
  6a7329:	jle    0x6a7345
  6a732b:	cmp    DWORD PTR [rbp-0x14],0x18
  6a732f:	jg     0x6a7345
  6a7331:	mov    eax,DWORD PTR [rbp-0x14]
  6a7334:	sub    eax,0xd
  6a7337:	mov    rdx,QWORD PTR [rbp-0x38]
  6a733b:	cdqe
  6a733d:	mov    BYTE PTR [rdx+rax*1+0x1d78],0x1
  6a7345:	mov    eax,DWORD PTR [rbp-0x4c]
  6a7348:	mov    edx,DWORD PTR [rbp-0x14]
  6a734b:	add    edx,0x3f
  6a734e:	mov    rcx,QWORD PTR [rbp-0x38]
  6a7352:	movsxd rbx,edx
  6a7355:	movsxd rdx,eax
  6a7358:	mov    rax,rdx
  6a735b:	shl    rax,0x2
  6a735f:	add    rax,rdx
  6a7362:	add    rax,rax
  6a7365:	add    rax,rdx
  6a7368:	shl    rax,0x3
  6a736c:	add    rax,rbx
  6a736f:	lea    rdx,[rax+0x24]
  6a7373:	mov    eax,DWORD PTR [rbp-0x20]
  6a7376:	mov    DWORD PTR [rcx+rdx*4+0x8],eax
  6a737a:	jmp    0x6a738f
  6a737c:	add    DWORD PTR [rbp-0x14],0x1
  6a7380:	cmp    DWORD PTR [rbp-0x14],0x18
  6a7384:	setle  al
  6a7387:	test   al,al
  6a7389:	jne    0x6a72f8
  6a738f:	add    rsp,0x48
  6a7393:	pop    rbx
  6a7394:	leave
  6a7395:	ret


# ARCHIVE ENTRY: evidence/function-6a7396.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000006a7396 <.data+0x2a7396>:
  6a7396:	push   rbp
  6a7397:	mov    rbp,rsp
  6a739a:	sub    rsp,0x50
  6a739e:	mov    QWORD PTR [rbp-0x38],rdi
  6a73a2:	mov    DWORD PTR [rbp-0x3c],esi
  6a73a5:	mov    QWORD PTR [rbp-0x48],rdx
  6a73a9:	mov    DWORD PTR [rbp-0x4c],ecx
  6a73ac:	mov    QWORD PTR [rbp-0x30],0x0
  6a73b4:	mov    rax,QWORD PTR [rbp-0x48]
  6a73b8:	lea    rsi,[rip+0xd0d00d]        # 0x13b43cc
  6a73bf:	mov    rdi,rax
  6a73c2:	call   0x44b208
  6a73c7:	mov    QWORD PTR [rbp-0x28],rax
  6a73cb:	mov    eax,DWORD PTR [rbp-0x3c]
  6a73ce:	cmp    eax,0x4
  6a73d1:	je     0x6a74cd
  6a73d7:	cmp    eax,0x5
  6a73da:	je     0x6a75b4
  6a73e0:	cmp    eax,0x3
  6a73e3:	jne    0x6a7759
  6a73e9:	mov    edx,DWORD PTR [rbp-0x4c]
  6a73ec:	mov    rax,QWORD PTR [rbp-0x38]
  6a73f0:	movsxd rdx,edx
  6a73f3:	add    rdx,0x760
  6a73fa:	mov    eax,DWORD PTR [rax+rdx*4+0x4]
  6a73fe:	cmp    eax,0x13
  6a7401:	jg     0x6a775c
  6a7407:	mov    ecx,DWORD PTR [rbp-0x4c]
  6a740a:	mov    edx,DWORD PTR [rbp-0x4c]
  6a740d:	mov    rax,QWORD PTR [rbp-0x38]
  6a7411:	movsxd rdx,edx
  6a7414:	add    rdx,0x760
  6a741b:	mov    eax,DWORD PTR [rax+rdx*4+0x4]
  6a741f:	movsxd rdx,eax
  6a7422:	mov    rax,rdx
  6a7425:	shl    rax,0x3
  6a7429:	add    rax,rdx
  6a742c:	shl    rax,0x3
  6a7430:	movsxd rdx,ecx
  6a7433:	imul   rdx,rdx,0x5a0
  6a743a:	add    rax,rdx
  6a743d:	add    rax,0x1dd0
  6a7443:	add    rax,QWORD PTR [rbp-0x38]
  6a7447:	add    rax,0x8
  6a744b:	mov    QWORD PTR [rbp-0x30],rax
  6a744f:	mov    DWORD PTR [rbp-0xc],0x0
  6a7456:	jmp    0x6a7495
  6a7458:	mov    eax,DWORD PTR [rbp-0xc]
  6a745b:	cdqe
  6a745d:	mov    rdx,rax
  6a7460:	shl    rdx,0x5
  6a7464:	lea    rax,[rip+0xd0e7f5]        # 0x13b5c60
  6a746b:	lea    rax,[rdx+rax*1]
  6a746f:	mov    rdx,rax
  6a7472:	mov    rax,QWORD PTR [rbp-0x28]
  6a7476:	mov    rsi,rdx
  6a7479:	mov    rdi,rax
  6a747c:	call   0x44bc18
  6a7481:	test   eax,eax
  6a7483:	jne    0x6a7491
  6a7485:	mov    rax,QWORD PTR [rbp-0x30]
  6a7489:	mov    edx,DWORD PTR [rbp-0xc]
  6a748c:	mov    DWORD PTR [rax+0x3c],edx
  6a748f:	jmp    0x6a74a0
  6a7491:	add    DWORD PTR [rbp-0xc],0x1
  6a7495:	cmp    DWORD PTR [rbp-0xc],0x25
  6a7499:	setle  al
  6a749c:	test   al,al
  6a749e:	jne    0x6a7458
  6a74a0:	mov    eax,DWORD PTR [rbp-0x4c]
  6a74a3:	mov    rdx,QWORD PTR [rbp-0x38]
  6a74a7:	movsxd rcx,eax
  6a74aa:	add    rcx,0x760
  6a74b1:	mov    edx,DWORD PTR [rdx+rcx*4+0x4]
  6a74b5:	lea    ecx,[rdx+0x1]
  6a74b8:	mov    rdx,QWORD PTR [rbp-0x38]
  6a74bc:	cdqe
  6a74be:	add    rax,0x760
  6a74c4:	mov    DWORD PTR [rdx+rax*4+0x4],ecx
  6a74c8:	jmp    0x6a7696
  6a74cd:	mov    edx,DWORD PTR [rbp-0x4c]
  6a74d0:	mov    rax,QWORD PTR [rbp-0x38]
  6a74d4:	movsxd rdx,edx
  6a74d7:	add    rdx,0x24fc
  6a74de:	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  6a74e2:	cmp    eax,0x13
  6a74e5:	jg     0x6a775f
  6a74eb:	mov    ecx,DWORD PTR [rbp-0x4c]
  6a74ee:	mov    edx,DWORD PTR [rbp-0x4c]
  6a74f1:	mov    rax,QWORD PTR [rbp-0x38]
  6a74f5:	movsxd rdx,edx
  6a74f8:	add    rdx,0x24fc
  6a74ff:	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  6a7503:	movsxd rdx,eax
  6a7506:	mov    rax,rdx
  6a7509:	shl    rax,0x3
  6a750d:	add    rax,rdx
  6a7510:	shl    rax,0x3
  6a7514:	movsxd rdx,ecx
  6a7517:	imul   rdx,rdx,0x5a0
  6a751e:	add    rax,rdx
  6a7521:	add    rax,0x9440
  6a7527:	add    rax,QWORD PTR [rbp-0x38]
  6a752b:	add    rax,0xc
  6a752f:	mov    QWORD PTR [rbp-0x30],rax
  6a7533:	mov    DWORD PTR [rbp-0x8],0x0
  6a753a:	jmp    0x6a7579
  6a753c:	mov    eax,DWORD PTR [rbp-0x8]
  6a753f:	cdqe
  6a7541:	mov    rdx,rax
  6a7544:	shl    rdx,0x6
  6a7548:	lea    rax,[rip+0xd0ebd1]        # 0x13b6120
  6a754f:	lea    rax,[rdx+rax*1]
  6a7553:	mov    rdx,rax
  6a7556:	mov    rax,QWORD PTR [rbp-0x28]
  6a755a:	mov    rsi,rdx
  6a755d:	mov    rdi,rax
  6a7560:	call   0x44bc18
  6a7565:	test   eax,eax
  6a7567:	jne    0x6a7575
  6a7569:	mov    rax,QWORD PTR [rbp-0x30]
  6a756d:	mov    edx,DWORD PTR [rbp-0x8]
  6a7570:	mov    DWORD PTR [rax+0x3c],edx
  6a7573:	jmp    0x6a7587
  6a7575:	add    DWORD PTR [rbp-0x8],0x1
  6a7579:	cmp    DWORD PTR [rbp-0x8],0x241
  6a7580:	setle  al
  6a7583:	test   al,al
  6a7585:	jne    0x6a753c
  6a7587:	mov    eax,DWORD PTR [rbp-0x4c]
  6a758a:	mov    rdx,QWORD PTR [rbp-0x38]
  6a758e:	movsxd rcx,eax
  6a7591:	add    rcx,0x24fc
  6a7598:	mov    edx,DWORD PTR [rdx+rcx*4+0x8]
  6a759c:	lea    ecx,[rdx+0x1]
  6a759f:	mov    rdx,QWORD PTR [rbp-0x38]
  6a75a3:	cdqe
  6a75a5:	add    rax,0x24fc
  6a75ab:	mov    DWORD PTR [rdx+rax*4+0x8],ecx
  6a75af:	jmp    0x6a7696
  6a75b4:	mov    edx,DWORD PTR [rbp-0x4c]
  6a75b7:	mov    rax,QWORD PTR [rbp-0x38]
  6a75bb:	movsxd rdx,edx
  6a75be:	add    rdx,0x4298
  6a75c5:	mov    eax,DWORD PTR [rax+rdx*4+0xc]
  6a75c9:	cmp    eax,0x13
  6a75cc:	jg     0x6a7762
  6a75d2:	mov    ecx,DWORD PTR [rbp-0x4c]
  6a75d5:	mov    edx,DWORD PTR [rbp-0x4c]
  6a75d8:	mov    rax,QWORD PTR [rbp-0x38]
  6a75dc:	movsxd rdx,edx
  6a75df:	add    rdx,0x4298
  6a75e6:	mov    eax,DWORD PTR [rax+rdx*4+0xc]
  6a75ea:	movsxd rdx,eax
  6a75ed:	mov    rax,rdx
  6a75f0:	shl    rax,0x3
  6a75f4:	add    rax,rdx
  6a75f7:	shl    rax,0x3
  6a75fb:	movsxd rdx,ecx
  6a75fe:	imul   rdx,rdx,0x5a0
  6a7605:	add    rax,rdx
  6a7608:	add    rax,0x10ac0
  6a760e:	add    rax,QWORD PTR [rbp-0x38]
  6a7612:	mov    QWORD PTR [rbp-0x30],rax
  6a7616:	mov    DWORD PTR [rbp-0x4],0x0
  6a761d:	jmp    0x6a7662
  6a761f:	mov    eax,DWORD PTR [rbp-0x4]
  6a7622:	cdqe
  6a7624:	mov    rdx,rax
  6a7627:	shl    rdx,0x6
  6a762b:	lea    rax,[rip+0xd17b6e]        # 0x13bf1a0
  6a7632:	lea    rax,[rdx+rax*1]
  6a7636:	mov    rdx,rax
  6a7639:	mov    rax,QWORD PTR [rbp-0x28]
  6a763d:	mov    rsi,rdx
  6a7640:	mov    rdi,rax
  6a7643:	call   0x44bc18
  6a7648:	test   eax,eax
  6a764a:	jne    0x6a765e
  6a764c:	mov    eax,DWORD PTR [rbp-0x4]
  6a764f:	lea    edx,[rax+0x242]
  6a7655:	mov    rax,QWORD PTR [rbp-0x30]
  6a7659:	mov    DWORD PTR [rax+0x3c],edx
  6a765c:	jmp    0x6a766d
  6a765e:	add    DWORD PTR [rbp-0x4],0x1
  6a7662:	cmp    DWORD PTR [rbp-0x4],0x3f
  6a7666:	setle  al
  6a7669:	test   al,al
  6a766b:	jne    0x6a761f
  6a766d:	mov    eax,DWORD PTR [rbp-0x4c]
  6a7670:	mov    rdx,QWORD PTR [rbp-0x38]
  6a7674:	movsxd rcx,eax
  6a7677:	add    rcx,0x4298
  6a767e:	mov    edx,DWORD PTR [rdx+rcx*4+0xc]
  6a7682:	lea    ecx,[rdx+0x1]
  6a7685:	mov    rdx,QWORD PTR [rbp-0x38]
  6a7689:	cdqe
  6a768b:	add    rax,0x4298
  6a7691:	mov    DWORD PTR [rdx+rax*4+0xc],ecx
  6a7695:	nop
  6a7696:	mov    DWORD PTR [rbp-0x10],0x0
  6a769d:	jmp    0x6a76ee
  6a769f:	lea    rsi,[rip+0xd0cd26]        # 0x13b43cc
  6a76a6:	mov    edi,0x0
  6a76ab:	call   0x44b208
  6a76b0:	mov    QWORD PTR [rbp-0x20],rax
  6a76b4:	cmp    QWORD PTR [rbp-0x20],0x0
  6a76b9:	je     0x6a76ea
  6a76bb:	mov    rax,QWORD PTR [rbp-0x20]
  6a76bf:	movzx  eax,BYTE PTR [rax]
  6a76c2:	test   al,al
  6a76c4:	je     0x6a76ea
  6a76c6:	mov    rax,QWORD PTR [rbp-0x20]
  6a76ca:	mov    rdi,rax
  6a76cd:	call   0x44b298
  6a76d2:	mov    DWORD PTR [rbp-0x14],eax
  6a76d5:	mov    edx,DWORD PTR [rbp-0x10]
  6a76d8:	mov    rax,QWORD PTR [rbp-0x30]
  6a76dc:	movsxd rdx,edx
  6a76df:	lea    rcx,[rdx+0x4]
  6a76e3:	mov    edx,DWORD PTR [rbp-0x14]
  6a76e6:	mov    DWORD PTR [rax+rcx*4+0x4],edx
  6a76ea:	add    DWORD PTR [rbp-0x10],0x1
  6a76ee:	cmp    DWORD PTR [rbp-0x10],0x9
  6a76f2:	setle  al
  6a76f5:	test   al,al
  6a76f7:	jne    0x6a769f
  6a76f9:	mov    DWORD PTR [rbp-0x10],0x0
  6a7700:	jmp    0x6a774c
  6a7702:	lea    rsi,[rip+0xd0ccc3]        # 0x13b43cc
  6a7709:	mov    edi,0x0
  6a770e:	call   0x44b208
  6a7713:	mov    QWORD PTR [rbp-0x20],rax
  6a7717:	cmp    QWORD PTR [rbp-0x20],0x0
  6a771c:	je     0x6a7748
  6a771e:	mov    rax,QWORD PTR [rbp-0x20]
  6a7722:	movzx  eax,BYTE PTR [rax]
  6a7725:	test   al,al
  6a7727:	je     0x6a7748
  6a7729:	mov    rax,QWORD PTR [rbp-0x20]
  6a772d:	mov    rdi,rax
  6a7730:	call   0x44b298
  6a7735:	mov    DWORD PTR [rbp-0x14],eax
  6a7738:	mov    edx,DWORD PTR [rbp-0x10]
  6a773b:	mov    rax,QWORD PTR [rbp-0x30]
  6a773f:	movsxd rdx,edx
  6a7742:	mov    ecx,DWORD PTR [rbp-0x14]
  6a7745:	mov    DWORD PTR [rax+rdx*4],ecx
  6a7748:	add    DWORD PTR [rbp-0x10],0x1
  6a774c:	cmp    DWORD PTR [rbp-0x10],0x4
  6a7750:	setle  al
  6a7753:	test   al,al
  6a7755:	jne    0x6a7702
  6a7757:	jmp    0x6a7763
  6a7759:	nop
  6a775a:	jmp    0x6a7763
  6a775c:	nop
  6a775d:	jmp    0x6a7763
  6a775f:	nop
  6a7760:	jmp    0x6a7763
  6a7762:	nop
  6a7763:	leave
  6a7764:	ret
  6a7765:	nop


# ARCHIVE ENTRY: evidence/function-6aa77e.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000006aa77e <.data+0x2aa77e>:
  6aa77e:	push   rbp
  6aa77f:	mov    rbp,rsp
  6aa782:	push   rbx
  6aa783:	sub    rsp,0x28
  6aa787:	mov    QWORD PTR [rbp-0x18],rdi
  6aa78b:	mov    QWORD PTR [rbp-0x20],rsi
  6aa78f:	mov    DWORD PTR [rbp-0x24],edx
  6aa792:	mov    DWORD PTR [rbp-0x28],ecx
  6aa795:	mov    DWORD PTR [rbp-0x2c],r8d
  6aa799:	cmp    DWORD PTR [rbp-0x2c],0x0
  6aa79d:	jne    0x6aa7b8
  6aa79f:	mov    ecx,DWORD PTR [rbp-0x28]
  6aa7a2:	mov    edx,DWORD PTR [rbp-0x24]
  6aa7a5:	mov    rbx,QWORD PTR [rbp-0x20]
  6aa7a9:	mov    rax,QWORD PTR [rbp-0x18]
  6aa7ad:	mov    rsi,rbx
  6aa7b0:	mov    rdi,rax
  6aa7b3:	call   0x6a59b6
  6aa7b8:	mov    eax,DWORD PTR [rbp-0x28]
  6aa7bb:	mov    rcx,QWORD PTR [rbp-0x18]
  6aa7bf:	movsxd rdx,eax
  6aa7c2:	mov    rax,rdx
  6aa7c5:	shl    rax,0x2
  6aa7c9:	add    rax,rdx
  6aa7cc:	add    rax,rax
  6aa7cf:	add    rax,rdx
  6aa7d2:	shl    rax,0x5
  6aa7d6:	lea    rax,[rcx+rax*1]
  6aa7da:	add    rax,0x90
  6aa7e0:	mov    eax,DWORD PTR [rax+0x8]
  6aa7e3:	test   eax,eax
  6aa7e5:	jne    0x6aa82f
  6aa7e7:	mov    ecx,DWORD PTR [rbp-0x24]
  6aa7ea:	mov    edx,DWORD PTR [rbp-0x28]
  6aa7ed:	mov    rbx,QWORD PTR [rbp-0x20]
  6aa7f1:	mov    rax,QWORD PTR [rbp-0x18]
  6aa7f5:	mov    rsi,rbx
  6aa7f8:	mov    rdi,rax
  6aa7fb:	call   0x6a6200
  6aa800:	mov    eax,DWORD PTR [rbp-0x28]
  6aa803:	mov    rcx,QWORD PTR [rbp-0x18]
  6aa807:	movsxd rdx,eax
  6aa80a:	mov    rax,rdx
  6aa80d:	shl    rax,0x2
  6aa811:	add    rax,rdx
  6aa814:	add    rax,rax
  6aa817:	add    rax,rdx
  6aa81a:	shl    rax,0x5
  6aa81e:	lea    rax,[rcx+rax*1]
  6aa822:	add    rax,0x90
  6aa828:	mov    DWORD PTR [rax+0x8],0x1
  6aa82f:	mov    eax,0x1
  6aa834:	add    rsp,0x28
  6aa838:	pop    rbx
  6aa839:	leave
  6aa83a:	ret
  6aa83b:	nop


# ARCHIVE ENTRY: evidence/function-6ab57e.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000006ab57e <.data+0x2ab57e>:
  6ab57e:	push   rbp
  6ab57f:	mov    rbp,rsp
  6ab582:	push   rbx
  6ab583:	sub    rsp,0x38
  6ab587:	mov    QWORD PTR [rbp-0x28],rdi
  6ab58b:	mov    DWORD PTR [rbp-0x2c],esi
  6ab58e:	mov    DWORD PTR [rbp-0x30],edx
  6ab591:	mov    QWORD PTR [rbp-0x38],rcx
  6ab595:	mov    rax,QWORD PTR [rbp-0x28]
  6ab599:	mov    rax,QWORD PTR [rax]
  6ab59c:	add    rax,0x18
  6ab5a0:	mov    rax,QWORD PTR [rax]
  6ab5a3:	mov    edx,DWORD PTR [rbp-0x30]
  6ab5a6:	mov    ebx,DWORD PTR [rbp-0x2c]
  6ab5a9:	mov    rcx,QWORD PTR [rbp-0x28]
  6ab5ad:	mov    esi,ebx
  6ab5af:	mov    rdi,rcx
  6ab5b2:	call   rax
  6ab5b4:	mov    DWORD PTR [rbp-0x14],eax
  6ab5b7:	cmp    QWORD PTR [rbp-0x38],0x0
  6ab5bc:	je     0x6ab5ed
  6ab5be:	mov    rax,QWORD PTR [rbp-0x28]
  6ab5c2:	mov    eax,DWORD PTR [rax+0x8]
  6ab5c5:	mov    rdx,QWORD PTR [rbp-0x38]
  6ab5c9:	lea    rbx,[rdx+0x1928]
  6ab5d0:	mov    ecx,DWORD PTR [rbp-0x14]
  6ab5d3:	mov    edx,DWORD PTR [rbp-0x2c]
  6ab5d6:	mov    r8d,ecx
  6ab5d9:	mov    ecx,edx
  6ab5db:	mov    edx,0x1
  6ab5e0:	mov    esi,eax
  6ab5e2:	mov    rdi,rbx
  6ab5e5:	call   0xcc214e
  6ab5ea:	mov    DWORD PTR [rbp-0x14],eax
  6ab5ed:	mov    eax,DWORD PTR [rbp-0x14]
  6ab5f0:	add    rsp,0x38
  6ab5f4:	pop    rbx
  6ab5f5:	leave
  6ab5f6:	ret


# ARCHIVE ENTRY: evidence/function-6b13e4.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000006b13e4 <.data+0x2b13e4>:
  6b13e4:	push   rbp
  6b13e5:	mov    rbp,rsp
  6b13e8:	mov    QWORD PTR [rbp-0x8],rdi
  6b13ec:	mov    DWORD PTR [rbp-0xc],esi
  6b13ef:	mov    edx,DWORD PTR [rbp-0xc]
  6b13f2:	mov    rax,QWORD PTR [rbp-0x8]
  6b13f6:	movsxd rdx,edx
  6b13f9:	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  6b13fd:	leave
  6b13fe:	ret
  6b13ff:	nop


# ARCHIVE ENTRY: evidence/function-6b1400.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000006b1400 <.data+0x2b1400>:
  6b1400:	push   rbp
  6b1401:	mov    rbp,rsp
  6b1404:	push   rbx
  6b1405:	mov    QWORD PTR [rbp-0x10],rdi
  6b1409:	mov    DWORD PTR [rbp-0x14],esi
  6b140c:	mov    DWORD PTR [rbp-0x18],edx
  6b140f:	mov    eax,DWORD PTR [rbp-0x18]
  6b1412:	mov    edx,DWORD PTR [rbp-0x14]
  6b1415:	mov    rcx,QWORD PTR [rbp-0x10]
  6b1419:	movsxd rbx,edx
  6b141c:	movsxd rdx,eax
  6b141f:	mov    rax,rdx
  6b1422:	shl    rax,0x2
  6b1426:	add    rax,rdx
  6b1429:	add    rax,rax
  6b142c:	add    rax,rdx
  6b142f:	shl    rax,0x3
  6b1433:	add    rax,rbx
  6b1436:	add    rax,0x24
  6b143a:	mov    eax,DWORD PTR [rcx+rax*4+0x8]
  6b143e:	pop    rbx
  6b143f:	leave
  6b1440:	ret
  6b1441:	nop


# ARCHIVE ENTRY: evidence/function-713cae.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

0000000000713cae <.data+0x313cae>:
  713cae:	push   rbp
  713caf:	mov    rbp,rsp
  713cb2:	push   rbx
  713cb3:	sub    rsp,0x28
  713cb7:	mov    QWORD PTR [rbp-0x18],rdi
  713cbb:	mov    DWORD PTR [rbp-0x1c],esi
  713cbe:	mov    QWORD PTR [rbp-0x28],rdx
  713cc2:	mov    DWORD PTR [rbp-0x2c],ecx
  713cc5:	cmp    DWORD PTR [rbp-0x2c],0x0
  713cc9:	je     0x713cf0
  713ccb:	mov    eax,DWORD PTR [rbp-0x1c]
  713cce:	mov    edx,eax
  713cd0:	neg    edx
  713cd2:	mov    rax,QWORD PTR [rbp-0x28]
  713cd6:	add    rax,0x1c0
  713cdc:	mov    ecx,0x1
  713ce1:	mov    esi,0xe9
  713ce6:	mov    rdi,rax
  713ce9:	call   0x60abe0
  713cee:	jmp    0x713d12
  713cf0:	mov    rax,QWORD PTR [rbp-0x28]
  713cf4:	lea    rbx,[rax+0x1c0]
  713cfb:	mov    eax,DWORD PTR [rbp-0x1c]
  713cfe:	mov    ecx,0x1
  713d03:	mov    edx,eax
  713d05:	mov    esi,0xe9
  713d0a:	mov    rdi,rbx
  713d0d:	call   0x60abe0
  713d12:	mov    rax,QWORD PTR [rbp-0x28]
  713d16:	add    rax,0x1c0
  713d1c:	mov    rdi,rax
  713d1f:	call   0x609580
  713d24:	add    rsp,0x28
  713d28:	pop    rbx
  713d29:	leave
  713d2a:	ret
  713d2b:	nop


# ARCHIVE ENTRY: evidence/function-71b65c.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

000000000071b65c <.data+0x31b65c>:
  71b65c:	push   rbp
  71b65d:	mov    rbp,rsp
  71b660:	push   rbx
  71b661:	sub    rsp,0x28
  71b665:	mov    QWORD PTR [rbp-0x18],rdi
  71b669:	mov    DWORD PTR [rbp-0x1c],esi
  71b66c:	mov    QWORD PTR [rbp-0x28],rdx
  71b670:	mov    DWORD PTR [rbp-0x2c],ecx
  71b673:	cmp    DWORD PTR [rbp-0x2c],0x0
  71b677:	je     0x71b69e
  71b679:	mov    eax,DWORD PTR [rbp-0x1c]
  71b67c:	mov    edx,eax
  71b67e:	neg    edx
  71b680:	mov    rax,QWORD PTR [rbp-0x28]
  71b684:	add    rax,0x1c0
  71b68a:	mov    ecx,0x1
  71b68f:	mov    esi,0x1d
  71b694:	mov    rdi,rax
  71b697:	call   0x60abe0
  71b69c:	jmp    0x71b6c0
  71b69e:	mov    rax,QWORD PTR [rbp-0x28]
  71b6a2:	lea    rbx,[rax+0x1c0]
  71b6a9:	mov    eax,DWORD PTR [rbp-0x1c]
  71b6ac:	mov    ecx,0x1
  71b6b1:	mov    edx,eax
  71b6b3:	mov    esi,0x1d
  71b6b8:	mov    rdi,rbx
  71b6bb:	call   0x60abe0
  71b6c0:	mov    rax,QWORD PTR [rbp-0x28]
  71b6c4:	add    rax,0x1c0
  71b6ca:	mov    rdi,rax
  71b6cd:	call   0x609b7e
  71b6d2:	add    rsp,0x28
  71b6d6:	pop    rbx
  71b6d7:	leave
  71b6d8:	ret
  71b6d9:	nop


# ARCHIVE ENTRY: evidence/function-71b758.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

000000000071b758 <.data+0x31b758>:
  71b758:	push   rbp
  71b759:	mov    rbp,rsp
  71b75c:	push   rbx
  71b75d:	sub    rsp,0x28
  71b761:	mov    QWORD PTR [rbp-0x18],rdi
  71b765:	mov    DWORD PTR [rbp-0x1c],esi
  71b768:	mov    QWORD PTR [rbp-0x28],rdx
  71b76c:	mov    DWORD PTR [rbp-0x2c],ecx
  71b76f:	cmp    DWORD PTR [rbp-0x2c],0x0
  71b773:	je     0x71b79a
  71b775:	mov    eax,DWORD PTR [rbp-0x1c]
  71b778:	mov    edx,eax
  71b77a:	neg    edx
  71b77c:	mov    rax,QWORD PTR [rbp-0x28]
  71b780:	add    rax,0x1c0
  71b786:	mov    ecx,0x1
  71b78b:	mov    esi,0x77
  71b790:	mov    rdi,rax
  71b793:	call   0x60abe0
  71b798:	jmp    0x71b7bc
  71b79a:	mov    rax,QWORD PTR [rbp-0x28]
  71b79e:	lea    rbx,[rax+0x1c0]
  71b7a5:	mov    eax,DWORD PTR [rbp-0x1c]
  71b7a8:	mov    ecx,0x1
  71b7ad:	mov    edx,eax
  71b7af:	mov    esi,0x77
  71b7b4:	mov    rdi,rbx
  71b7b7:	call   0x60abe0
  71b7bc:	mov    rax,QWORD PTR [rbp-0x28]
  71b7c0:	add    rax,0x1c0
  71b7c6:	mov    rdi,rax
  71b7c9:	call   0x609b7e
  71b7ce:	add    rsp,0x28
  71b7d2:	pop    rbx
  71b7d3:	leave
  71b7d4:	ret
  71b7d5:	nop


# ARCHIVE ENTRY: evidence/function-71b950.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

000000000071b950 <.data+0x31b950>:
  71b950:	push   rbp
  71b951:	mov    rbp,rsp
  71b954:	push   rbx
  71b955:	sub    rsp,0x28
  71b959:	mov    QWORD PTR [rbp-0x18],rdi
  71b95d:	mov    DWORD PTR [rbp-0x1c],esi
  71b960:	mov    QWORD PTR [rbp-0x28],rdx
  71b964:	mov    DWORD PTR [rbp-0x2c],ecx
  71b967:	cmp    DWORD PTR [rbp-0x2c],0x0
  71b96b:	je     0x71b992
  71b96d:	mov    eax,DWORD PTR [rbp-0x1c]
  71b970:	mov    edx,eax
  71b972:	neg    edx
  71b974:	mov    rax,QWORD PTR [rbp-0x28]
  71b978:	add    rax,0x1c0
  71b97e:	mov    ecx,0x1
  71b983:	mov    esi,0x79
  71b988:	mov    rdi,rax
  71b98b:	call   0x60abe0
  71b990:	jmp    0x71b9b4
  71b992:	mov    rax,QWORD PTR [rbp-0x28]
  71b996:	lea    rbx,[rax+0x1c0]
  71b99d:	mov    eax,DWORD PTR [rbp-0x1c]
  71b9a0:	mov    ecx,0x1
  71b9a5:	mov    edx,eax
  71b9a7:	mov    esi,0x79
  71b9ac:	mov    rdi,rbx
  71b9af:	call   0x60abe0
  71b9b4:	mov    rax,QWORD PTR [rbp-0x28]
  71b9b8:	add    rax,0x1c0
  71b9be:	mov    rdi,rax
  71b9c1:	call   0x609b7e
  71b9c6:	add    rsp,0x28
  71b9ca:	pop    rbx
  71b9cb:	leave
  71b9cc:	ret
  71b9cd:	nop


# ARCHIVE ENTRY: evidence/function-71b9ce.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

000000000071b9ce <.data+0x31b9ce>:
  71b9ce:	push   rbp
  71b9cf:	mov    rbp,rsp
  71b9d2:	push   rbx
  71b9d3:	sub    rsp,0x28
  71b9d7:	mov    QWORD PTR [rbp-0x18],rdi
  71b9db:	mov    DWORD PTR [rbp-0x1c],esi
  71b9de:	mov    QWORD PTR [rbp-0x28],rdx
  71b9e2:	mov    DWORD PTR [rbp-0x2c],ecx
  71b9e5:	cmp    DWORD PTR [rbp-0x2c],0x0
  71b9e9:	je     0x71ba10
  71b9eb:	mov    eax,DWORD PTR [rbp-0x1c]
  71b9ee:	mov    edx,eax
  71b9f0:	neg    edx
  71b9f2:	mov    rax,QWORD PTR [rbp-0x28]
  71b9f6:	add    rax,0x1c0
  71b9fc:	mov    ecx,0x1
  71ba01:	mov    esi,0x1c
  71ba06:	mov    rdi,rax
  71ba09:	call   0x60abe0
  71ba0e:	jmp    0x71ba32
  71ba10:	mov    rax,QWORD PTR [rbp-0x28]
  71ba14:	lea    rbx,[rax+0x1c0]
  71ba1b:	mov    eax,DWORD PTR [rbp-0x1c]
  71ba1e:	mov    ecx,0x1
  71ba23:	mov    edx,eax
  71ba25:	mov    esi,0x1c
  71ba2a:	mov    rdi,rbx
  71ba2d:	call   0x60abe0
  71ba32:	mov    rax,QWORD PTR [rbp-0x28]
  71ba36:	add    rax,0x1c0
  71ba3c:	mov    rdi,rax
  71ba3f:	call   0x609b7e
  71ba44:	add    rsp,0x28
  71ba48:	pop    rbx
  71ba49:	leave
  71ba4a:	ret
  71ba4b:	nop


# ARCHIVE ENTRY: evidence/function-72050c.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

000000000072050c <.data+0x32050c>:
  72050c:	push   rbp
  72050d:	mov    rbp,rsp
  720510:	push   rbx
  720511:	sub    rsp,0x28
  720515:	mov    QWORD PTR [rbp-0x18],rdi
  720519:	mov    DWORD PTR [rbp-0x1c],esi
  72051c:	mov    QWORD PTR [rbp-0x28],rdx
  720520:	mov    DWORD PTR [rbp-0x2c],ecx
  720523:	cmp    DWORD PTR [rbp-0x1c],0x0
  720527:	jle    0x720601
  72052d:	cmp    DWORD PTR [rbp-0x2c],0x0
  720531:	je     0x72059b
  720533:	mov    eax,DWORD PTR [rbp-0x1c]
  720536:	mov    edx,eax
  720538:	neg    edx
  72053a:	mov    rax,QWORD PTR [rbp-0x28]
  72053e:	add    rax,0x1c0
  720544:	mov    ecx,0x1
  720549:	mov    esi,0xd1
  72054e:	mov    rdi,rax
  720551:	call   0x60abe0
  720556:	mov    rax,QWORD PTR [rbp-0x28]
  72055a:	add    rax,0x1c0
  720560:	mov    esi,0xd1
  720565:	mov    rdi,rax
  720568:	call   0x4d483a
  72056d:	shr    eax,0x1f
  720570:	test   al,al
  720572:	je     0x720602
  720578:	mov    rax,QWORD PTR [rbp-0x28]
  72057c:	add    rax,0x1c0
  720582:	mov    ecx,0x0
  720587:	mov    edx,0x0
  72058c:	mov    esi,0xd1
  720591:	mov    rdi,rax
  720594:	call   0x60abe0
  720599:	jmp    0x720602
  72059b:	mov    rax,QWORD PTR [rbp-0x28]
  72059f:	lea    rbx,[rax+0x1c0]
  7205a6:	mov    eax,DWORD PTR [rbp-0x1c]
  7205a9:	mov    ecx,0x1
  7205ae:	mov    edx,eax
  7205b0:	mov    esi,0xd1
  7205b5:	mov    rdi,rbx
  7205b8:	call   0x60abe0
  7205bd:	mov    rax,QWORD PTR [rbp-0x28]
  7205c1:	add    rax,0x1c0
  7205c7:	mov    esi,0xd1
  7205cc:	mov    rdi,rax
  7205cf:	call   0x4d483a
  7205d4:	cmp    eax,0x64
  7205d7:	setg   al
  7205da:	test   al,al
  7205dc:	je     0x720602
  7205de:	mov    rax,QWORD PTR [rbp-0x28]
  7205e2:	add    rax,0x1c0
  7205e8:	mov    ecx,0x0
  7205ed:	mov    edx,0x64
  7205f2:	mov    esi,0xd1
  7205f7:	mov    rdi,rax
  7205fa:	call   0x60abe0
  7205ff:	jmp    0x720602
  720601:	nop
  720602:	add    rsp,0x28
  720606:	pop    rbx
  720607:	leave
  720608:	ret
  720609:	nop


# ARCHIVE ENTRY: evidence/function-72f838.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

000000000072f838 <.data+0x32f838>:
  72f838:	push   rbp
  72f839:	mov    rbp,rsp
  72f83c:	push   rbx
  72f83d:	sub    rsp,0x28
  72f841:	mov    QWORD PTR [rbp-0x18],rdi
  72f845:	mov    DWORD PTR [rbp-0x1c],esi
  72f848:	mov    QWORD PTR [rbp-0x28],rdx
  72f84c:	mov    DWORD PTR [rbp-0x2c],ecx
  72f84f:	mov    ebx,DWORD PTR [rbp-0x2c]
  72f852:	mov    rcx,QWORD PTR [rbp-0x28]
  72f856:	mov    edx,DWORD PTR [rbp-0x1c]
  72f859:	mov    rax,QWORD PTR [rbp-0x18]
  72f85d:	mov    r9d,0xffffffff
  72f863:	mov    r8d,ebx
  72f866:	mov    esi,0x1ca
  72f86b:	mov    rdi,rax
  72f86e:	call   0x72efd2
  72f873:	add    rsp,0x28
  72f877:	pop    rbx
  72f878:	leave
  72f879:	ret


# ARCHIVE ENTRY: evidence/function-72f9b8.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

000000000072f9b8 <.data+0x32f9b8>:
  72f9b8:	push   rbp
  72f9b9:	mov    rbp,rsp
  72f9bc:	push   rbx
  72f9bd:	sub    rsp,0x28
  72f9c1:	mov    QWORD PTR [rbp-0x18],rdi
  72f9c5:	mov    DWORD PTR [rbp-0x1c],esi
  72f9c8:	mov    QWORD PTR [rbp-0x28],rdx
  72f9cc:	mov    DWORD PTR [rbp-0x2c],ecx
  72f9cf:	mov    ebx,DWORD PTR [rbp-0x2c]
  72f9d2:	mov    rcx,QWORD PTR [rbp-0x28]
  72f9d6:	mov    edx,DWORD PTR [rbp-0x1c]
  72f9d9:	mov    rax,QWORD PTR [rbp-0x18]
  72f9dd:	mov    r8d,ebx
  72f9e0:	mov    esi,0x1d0
  72f9e5:	mov    rdi,rax
  72f9e8:	call   0x72f0de
  72f9ed:	add    rsp,0x28
  72f9f1:	pop    rbx
  72f9f2:	leave
  72f9f3:	ret


# ARCHIVE ENTRY: evidence/function-72f9f4.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

000000000072f9f4 <.data+0x32f9f4>:
  72f9f4:	push   rbp
  72f9f5:	mov    rbp,rsp
  72f9f8:	push   rbx
  72f9f9:	sub    rsp,0x28
  72f9fd:	mov    QWORD PTR [rbp-0x18],rdi
  72fa01:	mov    DWORD PTR [rbp-0x1c],esi
  72fa04:	mov    QWORD PTR [rbp-0x28],rdx
  72fa08:	mov    DWORD PTR [rbp-0x2c],ecx
  72fa0b:	mov    ebx,DWORD PTR [rbp-0x2c]
  72fa0e:	mov    rcx,QWORD PTR [rbp-0x28]
  72fa12:	mov    edx,DWORD PTR [rbp-0x1c]
  72fa15:	mov    rax,QWORD PTR [rbp-0x18]
  72fa19:	mov    r8d,ebx
  72fa1c:	mov    esi,0x1d1
  72fa21:	mov    rdi,rax
  72fa24:	call   0x72f0de
  72fa29:	add    rsp,0x28
  72fa2d:	pop    rbx
  72fa2e:	leave
  72fa2f:	ret


# ARCHIVE ENTRY: evidence/function-72fb50.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

000000000072fb50 <.data+0x32fb50>:
  72fb50:	push   rbp
  72fb51:	mov    rbp,rsp
  72fb54:	push   rbx
  72fb55:	sub    rsp,0x28
  72fb59:	mov    QWORD PTR [rbp-0x18],rdi
  72fb5d:	mov    DWORD PTR [rbp-0x1c],esi
  72fb60:	mov    QWORD PTR [rbp-0x28],rdx
  72fb64:	mov    DWORD PTR [rbp-0x2c],ecx
  72fb67:	mov    ebx,DWORD PTR [rbp-0x2c]
  72fb6a:	mov    rcx,QWORD PTR [rbp-0x28]
  72fb6e:	mov    edx,DWORD PTR [rbp-0x1c]
  72fb71:	mov    rax,QWORD PTR [rbp-0x18]
  72fb75:	mov    r9d,0x64
  72fb7b:	mov    r8d,ebx
  72fb7e:	mov    esi,0x1d6
  72fb83:	mov    rdi,rax
  72fb86:	call   0x72efd2
  72fb8b:	add    rsp,0x28
  72fb8f:	pop    rbx
  72fb90:	leave
  72fb91:	ret


# ARCHIVE ENTRY: evidence/function-72fb92.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

000000000072fb92 <.data+0x32fb92>:
  72fb92:	push   rbp
  72fb93:	mov    rbp,rsp
  72fb96:	push   rbx
  72fb97:	sub    rsp,0x28
  72fb9b:	mov    QWORD PTR [rbp-0x18],rdi
  72fb9f:	mov    DWORD PTR [rbp-0x1c],esi
  72fba2:	mov    QWORD PTR [rbp-0x28],rdx
  72fba6:	mov    DWORD PTR [rbp-0x2c],ecx
  72fba9:	mov    ebx,DWORD PTR [rbp-0x2c]
  72fbac:	mov    rcx,QWORD PTR [rbp-0x28]
  72fbb0:	mov    edx,DWORD PTR [rbp-0x1c]
  72fbb3:	mov    rax,QWORD PTR [rbp-0x18]
  72fbb7:	mov    r9d,0x64
  72fbbd:	mov    r8d,ebx
  72fbc0:	mov    esi,0x1d7
  72fbc5:	mov    rdi,rax
  72fbc8:	call   0x72efd2
  72fbcd:	add    rsp,0x28
  72fbd1:	pop    rbx
  72fbd2:	leave
  72fbd3:	ret


# ARCHIVE ENTRY: evidence/function-cc214e.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

0000000000cc214e <.data+0x8c214e>:
  cc214e:	push   rbp
  cc214f:	mov    rbp,rsp
  cc2152:	push   rbx
  cc2153:	sub    rsp,0x38
  cc2157:	mov    QWORD PTR [rbp-0x28],rdi
  cc215b:	mov    DWORD PTR [rbp-0x2c],esi
  cc215e:	mov    DWORD PTR [rbp-0x30],edx
  cc2161:	mov    DWORD PTR [rbp-0x34],ecx
  cc2164:	mov    DWORD PTR [rbp-0x38],r8d
  cc2168:	mov    ecx,DWORD PTR [rbp-0x34]
  cc216b:	mov    edx,DWORD PTR [rbp-0x30]
  cc216e:	mov    ebx,DWORD PTR [rbp-0x2c]
  cc2171:	mov    rax,QWORD PTR [rbp-0x28]
  cc2175:	mov    esi,ebx
  cc2177:	mov    rdi,rax
  cc217a:	call   0xcc2040
  cc217f:	mov    QWORD PTR [rbp-0x20],rax
  cc2183:	mov    eax,DWORD PTR [rbp-0x38]
  cc2186:	mov    DWORD PTR [rbp-0x14],eax
  cc2189:	cmp    QWORD PTR [rbp-0x20],0x0
  cc218e:	je     0xcc21c4
  cc2190:	mov    rax,QWORD PTR [rbp-0x20]
  cc2194:	mov    ebx,DWORD PTR [rax+0x4]
  cc2197:	mov    rax,QWORD PTR [rbp-0x20]
  cc219b:	mov    eax,DWORD PTR [rax+0x8]
  cc219e:	add    eax,0x64
  cc21a1:	mov    ecx,eax
  cc21a3:	imul   ecx,DWORD PTR [rbp-0x38]
  cc21a7:	mov    edx,0x51eb851f
  cc21ac:	mov    eax,ecx
  cc21ae:	imul   edx
  cc21b0:	sar    edx,0x5
  cc21b3:	mov    eax,ecx
  cc21b5:	sar    eax,0x1f
  cc21b8:	mov    ecx,edx
  cc21ba:	sub    ecx,eax
  cc21bc:	mov    eax,ecx
  cc21be:	lea    eax,[rbx+rax*1]
  cc21c1:	mov    DWORD PTR [rbp-0x38],eax
  cc21c4:	mov    eax,DWORD PTR [rbp-0x38]
  cc21c7:	add    rsp,0x38
  cc21cb:	pop    rbx
  cc21cc:	leave
  cc21cd:	ret


# ARCHIVE ENTRY: evidence/function-d28628.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

0000000000d28628 <.data+0x928628>:
  d28628:	push   rbp
  d28629:	mov    rbp,rsp
  d2862c:	push   r13
  d2862e:	push   r12
  d28630:	push   rbx
  d28631:	sub    rsp,0x8
  d28635:	lea    rax,[rip+0x34070e4]        # 0x412f720
  d2863c:	movzx  eax,BYTE PTR [rax]
  d2863f:	test   al,al
  d28641:	jne    0xd286b8
  d28643:	lea    rdi,[rip+0x34070d6]        # 0x412f720
  d2864a:	call   0x44b2f8
  d2864f:	test   eax,eax
  d28651:	setne  al
  d28654:	test   al,al
  d28656:	je     0xd286b8
  d28658:	mov    ebx,0x0
  d2865d:	lea    rdi,[rip+0x34070dc]        # 0x412f740
  d28664:	call   0xd285f4
  d28669:	lea    rdi,[rip+0x34070b0]        # 0x412f720
  d28670:	call   0x44b648
  d28675:	mov    rax,QWORD PTR [rip+0x1163144]        # 0x1e8b7c0
  d2867c:	mov    rdx,QWORD PTR [rip+0x1165005]        # 0x1e8d688
  d28683:	lea    rsi,[rip+0x34070b6]        # 0x412f740
  d2868a:	mov    rdi,rax
  d2868d:	call   0x44bcf8
  d28692:	jmp    0xd286b8
  d28694:	mov    r12d,edx
  d28697:	mov    r13,rax
  d2869a:	test   bl,bl
  d2869c:	jne    0xd286aa
  d2869e:	lea    rdi,[rip+0x340707b]        # 0x412f720
  d286a5:	call   0x44b418
  d286aa:	mov    rax,r13
  d286ad:	movsxd rdx,r12d
  d286b0:	mov    rdi,rax
  d286b3:	call   0x44b828
  d286b8:	lea    rax,[rip+0x3407081]        # 0x412f740
  d286bf:	add    rsp,0x8
  d286c3:	pop    rbx
  d286c4:	pop    r12
  d286c6:	pop    r13
  d286c8:	leave
  d286c9:	ret


# ARCHIVE ENTRY: evidence/function-d28e82.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

0000000000d28e82 <.data+0x928e82>:
  d28e82:	push   rbp
  d28e83:	mov    rbp,rsp
  d28e86:	push   rbx
  d28e87:	sub    rsp,0x48
  d28e8b:	mov    QWORD PTR [rbp-0x28],rdi
  d28e8f:	mov    QWORD PTR [rbp-0x30],rsi
  d28e93:	mov    DWORD PTR [rbp-0x34],edx
  d28e96:	mov    QWORD PTR [rbp-0x40],rcx
  d28e9a:	mov    DWORD PTR [rbp-0x44],r8d
  d28e9e:	mov    DWORD PTR [rbp-0x48],r9d
  d28ea2:	mov    rax,QWORD PTR [rbp-0x30]
  d28ea6:	mov    rax,QWORD PTR [rax]
  d28ea9:	add    rax,0x50
  d28ead:	mov    rax,QWORD PTR [rax]
  d28eb0:	mov    edx,DWORD PTR [rbp-0x34]
  d28eb3:	movsxd rdx,edx
  d28eb6:	shl    rdx,0x2
  d28eba:	mov    rsi,rdx
  d28ebd:	add    rsi,QWORD PTR [rbp-0x28]
  d28ec1:	mov    ecx,DWORD PTR [rbp-0x44]
  d28ec4:	mov    rdx,QWORD PTR [rbp-0x40]
  d28ec8:	mov    rbx,QWORD PTR [rbp-0x30]
  d28ecc:	mov    r8,rsi
  d28ecf:	lea    rsi,[rip+0x7e2bec]        # 0x150bac2
  d28ed6:	mov    rdi,rbx
  d28ed9:	call   rax
  d28edb:	mov    DWORD PTR [rbp-0x14],eax
  d28ede:	mov    edx,DWORD PTR [rbp-0x34]
  d28ee1:	mov    rax,QWORD PTR [rbp-0x28]
  d28ee5:	movsxd rdx,edx
  d28ee8:	mov    eax,DWORD PTR [rax+rdx*4]
  d28eeb:	cmp    eax,DWORD PTR [rbp-0x44]
  d28eee:	jl     0xd28f02
  d28ef0:	mov    edx,DWORD PTR [rbp-0x34]
  d28ef3:	mov    rax,QWORD PTR [rbp-0x28]
  d28ef7:	movsxd rdx,edx
  d28efa:	mov    eax,DWORD PTR [rax+rdx*4]
  d28efd:	cmp    eax,DWORD PTR [rbp-0x48]
  d28f00:	jle    0xd28f49
  d28f02:	mov    edx,DWORD PTR [rbp-0x34]
  d28f05:	mov    rax,QWORD PTR [rbp-0x28]
  d28f09:	movsxd rdx,edx
  d28f0c:	mov    ecx,DWORD PTR [rbp-0x44]
  d28f0f:	mov    DWORD PTR [rax+rdx*4],ecx
  d28f12:	mov    ecx,DWORD PTR [rbp-0x48]
  d28f15:	mov    edx,DWORD PTR [rbp-0x44]
  d28f18:	mov    rax,QWORD PTR [rbp-0x40]
  d28f1c:	mov    r9d,ecx
  d28f1f:	mov    r8d,edx
  d28f22:	mov    rcx,rax
  d28f25:	lea    rdx,[rip+0x7e2814]        # 0x150b740
  d28f2c:	lea    rsi,[rip+0x7e2ba5]        # 0x150bad8
  d28f33:	mov    edi,0x1000003
  d28f38:	mov    eax,0x0
  d28f3d:	call   0xf6029c
  d28f42:	mov    eax,0x0
  d28f47:	jmp    0xd28f7a
  d28f49:	mov    edx,DWORD PTR [rbp-0x34]
  d28f4c:	mov    rax,QWORD PTR [rbp-0x28]
  d28f50:	movsxd rdx,edx
  d28f53:	mov    edx,DWORD PTR [rax+rdx*4]
  d28f56:	mov    rax,QWORD PTR [rbp-0x40]
  d28f5a:	mov    ecx,edx
  d28f5c:	mov    rdx,rax
  d28f5f:	lea    rsi,[rip+0x7e2ba7]        # 0x150bb0d
  d28f66:	mov    edi,0x6
  d28f6b:	mov    eax,0x0
  d28f70:	call   0xf6029c
  d28f75:	mov    eax,0x1
  d28f7a:	add    rsp,0x48
  d28f7e:	pop    rbx
  d28f7f:	leave
  d28f80:	ret


# ARCHIVE ENTRY: evidence/function-f628c6.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

0000000000f628c6 <.data+0xb628c6>:
  f628c6:	push   rbp
  f628c7:	mov    rbp,rsp
  f628ca:	mov    DWORD PTR [rbp-0x4],edi
  f628cd:	cmp    DWORD PTR [rbp-0x4],0x0
  f628d1:	je     0xf628fc
  f628d3:	mov    eax,DWORD PTR [rip+0xf3a4c7]        # 0x1e9cda0
  f628d9:	imul   eax,eax,0xf25
  f628df:	add    eax,0x7385
  f628e4:	mov    DWORD PTR [rip+0xf3a4b6],eax        # 0x1e9cda0
  f628ea:	mov    eax,DWORD PTR [rip+0xf3a4b0]        # 0x1e9cda0
  f628f0:	mov    edx,0x0
  f628f5:	div    DWORD PTR [rbp-0x4]
  f628f8:	mov    eax,edx
  f628fa:	jmp    0xf62901
  f628fc:	mov    eax,0x0
  f62901:	leave
  f62902:	ret

